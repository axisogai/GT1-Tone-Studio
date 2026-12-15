using System.Text.Json;

namespace GT1.Editor.Infrastructure.VisualAssets;

/// <summary>
/// Loads presentation-only asset metadata. It never changes GT-1 domain state
/// and never treats an equipment name as evidence of an effect mapping.
/// </summary>
public sealed class VisualAssetCatalogLoader
{
    private static readonly HashSet<string> Categories = new(StringComparer.Ordinal)
        { "amplifier", "pedal-or-processor", "expression-pedal", "wah", "rack-processor", "cabinet" };
    private static readonly HashSet<string> Relationships = new(StringComparer.Ordinal)
        { "exact", "illustrative", "generic", "unassigned" };
    private static readonly HashSet<string> Approvals = new(StringComparer.Ordinal)
        { "unreviewed", "approved", "rejected" };
    private static readonly HashSet<string> Views = new(StringComparer.Ordinal)
        { "top", "front", "perspective", "any", "unverified" };

    public VisualAssetCatalog Load(string manifestJson, string bindingsJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifestJson);
        ArgumentException.ThrowIfNullOrWhiteSpace(bindingsJson);

        using var manifestDoc = JsonDocument.Parse(manifestJson);
        using var bindingsDoc = JsonDocument.Parse(bindingsJson);
        var manifest = manifestDoc.RootElement;
        var registry = bindingsDoc.RootElement;
        RequireObject(manifest, "manifest");
        RequireObject(registry, "visual bindings");

        var manifestVersion = RequiredString(manifest, "schemaVersion");
        var registryVersion = RequiredString(registry, "schemaVersion");
        if (!string.Equals(manifestVersion, registryVersion, StringComparison.Ordinal))
            throw new InvalidDataException("Manifest and visual bindings schema versions do not match.");

        ValidatePolicy(registry);
        var assets = RequiredArray(manifest, "assets").EnumerateArray().Select(item =>
        {
            var id = RequiredString(item, "id");
            var fileName = RequiredString(item, "fileName");
            var sourcePath = RequiredString(item, "sourcePath");
            var extension = Path.GetExtension(fileName);
            if (!extension.Equals(".png", StringComparison.OrdinalIgnoreCase) &&
                !extension.Equals(".webp", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Asset '{id}' must use a PNG or WebP filename.");
            var category = RequiredString(item, "category");
            if (!Categories.Contains(category))
                throw new InvalidDataException($"Asset '{id}' has unsupported category '{category}'.");
            var view = OptionalString(item, "view") ?? "unverified";
            if (!Views.Contains(view))
                throw new InvalidDataException($"Asset '{id}' has unsupported view '{view}'.");
            var auditStatus = OptionalString(item, "auditStatus") ?? "metadata-pending";
            return new VisualAsset(id, fileName, sourcePath, category, view, auditStatus);
        }).ToArray();

        EnsureUnique(assets.Select(x => x.Id), "asset ID");
        EnsureUnique(assets.Select(x => x.FileName), "asset filename");
        var assetIds = assets.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);

        var fallbacksElement = RequiredObject(registry, "fallbacks");
        var fallbacks = fallbacksElement.EnumerateObject().ToDictionary(
            x => x.Name,
            x => x.Value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(x.Value.GetString())
                ? x.Value.GetString()!
                : throw new InvalidDataException($"Fallback '{x.Name}' must be a non-empty string."),
            StringComparer.Ordinal);

        var warnings = new List<string>();
        var bindings = new List<VisualAssetBinding>();
        foreach (var item in RequiredArray(registry, "bindings").EnumerateArray())
        {
            var assetId = RequiredString(item, "assetId");
            if (!assetIds.Contains(assetId))
                throw new InvalidDataException($"Binding references unknown asset '{assetId}'.");
            var relationship = RequiredString(item, "relationship");
            var approval = RequiredString(item, "approvalStatus");
            var view = RequiredString(item, "viewPreference");
            if (!Relationships.Contains(relationship))
                throw new InvalidDataException($"Unknown relationship '{relationship}'.");
            if (!Approvals.Contains(approval))
                throw new InvalidDataException($"Unknown approval status '{approval}'.");
            if (!Views.Contains(view))
                throw new InvalidDataException($"Unknown view preference '{view}'.");

            var evidence = item.TryGetProperty("sourceEvidence", out var evidenceElement)
                && evidenceElement.ValueKind == JsonValueKind.Array
                ? evidenceElement.EnumerateArray().Select(x => x.GetString()
                    ?? throw new InvalidDataException("Source evidence entries must be strings.")).ToArray()
                : Array.Empty<string>();

            if (approval == "approved" && evidence.Length == 0)
                throw new InvalidDataException($"Approved binding '{assetId}' requires source evidence.");
            if (relationship == "exact" && approval != "approved")
                throw new InvalidDataException($"Exact binding '{assetId}' must be approved.");
            if (approval != "approved")
                warnings.Add($"Asset '{assetId}' is not approved and must not be used as a selectable equipment match.");

            bindings.Add(new VisualAssetBinding(
                assetId,
                OptionalString(item, "targetBlockId"),
                OptionalString(item, "targetEffectTypeId"),
                relationship,
                approval,
                view,
                evidence));
        }

        EnsureUnique(bindings.Select(x => x.AssetId), "binding per asset");
        return new VisualAssetCatalog(manifestVersion, assets, fallbacks, bindings, warnings);
    }

    private static void ValidatePolicy(JsonElement registry)
    {
        var policy = RequiredObject(registry, "policy");
        foreach (var name in new[]
        {
            "domainStateIsAuthoritative",
            "assetMappingRequiresApproval",
            "realWorldProductNameIsNotGt1EffectEvidence",
            "unapprovedAssetsAreSelectable",
            "originalAssetsAreImmutable"
        })
        {
            var expectedValue = name == "unapprovedAssetsAreSelectable"
                ? JsonValueKind.False
                : JsonValueKind.True;

            if (!policy.TryGetProperty(name, out var value) || value.ValueKind != expectedValue)
                throw new InvalidDataException($"Visual asset policy '{name}' is missing or unsafe.");
        }
    }

    private static void EnsureUnique(IEnumerable<string> values, string label)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var value in values)
            if (!seen.Add(value)) throw new InvalidDataException($"Duplicate {label} '{value}'.");
    }

    private static void RequireObject(JsonElement value, string label)
    {
        if (value.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"{label} must be an object.");
    }

    private static JsonElement RequiredObject(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value))
            throw new InvalidDataException($"Missing object '{name}'.");
        RequireObject(value, name);
        return value;
    }

    private static JsonElement RequiredArray(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException($"'{name}' must be an array.");
        return value;
    }

    private static string RequiredString(JsonElement parent, string name) =>
        OptionalString(parent, name) is { Length: > 0 } value
            ? value : throw new InvalidDataException($"Missing or invalid string '{name}'.");

    private static string? OptionalString(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() : null;
}