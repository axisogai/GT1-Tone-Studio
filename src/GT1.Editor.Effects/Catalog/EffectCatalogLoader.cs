using System.Text.Json;
using GT1.Editor.Core.Models;

namespace GT1.Editor.Effects.Catalog;

/// <summary>Loads the authored JSON catalog without upgrading its evidence status.</summary>
public sealed class EffectCatalogLoader
{
    private static readonly HashSet<string> KnownStatuses =
        new(StringComparer.OrdinalIgnoreCase)
        { "documented", "conditional", "partially-transcribed", "family-listed", "unverified" };

    public CatalogLoadResult Load(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        using var document = JsonDocument.Parse(json, new JsonDocumentOptions
        {
            AllowTrailingCommas = false,
            CommentHandling = JsonCommentHandling.Disallow
        });
        var root = document.RootElement;
        RequireObject(root, "catalog root");
        var schemaVersion = RequiredString(root, "schemaVersion");
        var product = RequiredObject(root, "product");
        var manufacturer = RequiredString(product, "manufacturer");
        var model = RequiredString(product, "model");
        var status = RequiredString(root, "status");

        var blocks = RequiredArray(root, "blockFamilies").EnumerateArray()
            .Select(x => new CatalogBlockFamily(
                RequiredString(x, "id"), RequiredString(x, "label"),
                RequiredString(x, "kind"), RequiredString(x, "status"))).ToArray();
        EnsureUnique(blocks.Select(x => x.Id), "block family");

        var blockIds = blocks.Select(x => x.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var warnings = new List<string>();
        var effects = new List<EffectDefinition>();
        foreach (var item in RequiredArray(root, "effects").EnumerateArray())
        {
            var name = RequiredString(item, "name");
            var id = ToId(name);
            var supportedBlocks = RequiredArray(item, "blocks").EnumerateArray()
                .Select(x => x.GetString() ?? throw new InvalidDataException("Null block reference."))
                .ToArray();
            foreach (var block in supportedBlocks)
                if (!blockIds.Contains(block))
                    throw new InvalidDataException($"Effect '{name}' references unknown block '{block}'.");

            var evidence = OptionalString(item, "status") ?? "unverified";
            if (!KnownStatuses.Contains(evidence))
                warnings.Add($"Effect '{name}' uses unrecognized evidence status '{evidence}'.");

            var parameters = new List<ParameterDefinition>();
            if (item.TryGetProperty("parameters", out var parameterArray))
            {
                foreach (var parameter in parameterArray.EnumerateArray())
                {
                    var parameterName = RequiredString(parameter, "name");
                    var type = OptionalString(parameter, "type")?.ToLowerInvariant() switch
                    {
                        "boolean" => ParameterDataType.Boolean,
                        "integer" => ParameterDataType.Integer,
                        "decimal" or "float" => ParameterDataType.Decimal,
                        "enum" or "enumeration" => ParameterDataType.Enumeration,
                        "text" => ParameterDataType.Text,
                        "raw" => ParameterDataType.Raw,
                        _ => ParameterDataType.Unknown
                    };
                    decimal? min = OptionalDecimal(parameter, "min");
                    decimal? max = OptionalDecimal(parameter, "max");
                    if (min.HasValue && max.HasValue && min > max)
                        throw new InvalidDataException($"Invalid range for '{name}.{parameterName}'.");
                    var values = parameter.TryGetProperty("values", out var vals)
                        ? vals.EnumerateArray().Select(v => v.GetString() ?? string.Empty).ToArray()
                        : null;
                    parameters.Add(new ParameterDefinition(
                        ToId(parameterName), parameterName, type, min, max,
                        Unit: OptionalString(parameter, "unit"),
                        AllowedValues: values,
                        EvidenceStatus: OptionalString(parameter, "status") ?? "unverified",
                        SourceId: "parameter-guide",
                        SourcePage: OptionalInt(parameter, "sourcePage"),
                        AvailabilityCondition: OptionalString(parameter, "availability"),
                        EnumSource: OptionalString(parameter, "enumSource"),
                        SyncMode: OptionalString(parameter, "syncMode"),
                        TslKeys: OptionalStringArray(parameter, "tslKeys"),
                        TslKeyEncoding: OptionalString(parameter, "tslKeyEncoding")));
                }
            }
            EnsureUnique(parameters.Select(x => x.Id), $"parameter in {name}");
            var categoryKey = OptionalString(item, "category");
            effects.Add(new EffectDefinition(id, name, supportedBlocks, parameters, evidence, categoryKey));
            if (evidence is "family-listed" or "partially-transcribed")
                warnings.Add($"{name}: catalog evidence is {evidence}; do not expose as a complete editable definition.");
        }
        EnsureUnique(effects.Select(x => x.Id), "effect");

        if (!string.Equals(status, "complete", StringComparison.OrdinalIgnoreCase))
            warnings.Add($"Catalog status is '{status}'; it is not production-complete.");
        return new CatalogLoadResult(schemaVersion, manufacturer, model, status,
            effects, blocks, warnings);
    }

    private static string ToId(string value) =>
        new string(value.Trim().ToUpperInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray()).Trim('_');

    private static void EnsureUnique(IEnumerable<string> values, string kind)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var value in values)
            if (!seen.Add(value)) throw new InvalidDataException($"Duplicate {kind} ID '{value}'.");
    }

    private static void RequireObject(JsonElement value, string name)
    {
        if (value.ValueKind != JsonValueKind.Object) throw new InvalidDataException($"{name} must be an object.");
    }
    private static JsonElement RequiredObject(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value)) throw new InvalidDataException($"Missing '{name}'.");
        RequireObject(value, name); return value;
    }
    private static JsonElement RequiredArray(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException($"'{name}' must be an array.");
        return value;
    }
    private static string RequiredString(JsonElement parent, string name) =>
        OptionalString(parent, name) ?? throw new InvalidDataException($"Missing or invalid string '{name}'.");
    private static string? OptionalString(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() : null;
    private static IReadOnlyList<string>? OptionalStringArray(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Array)
            return null;
        return value.EnumerateArray()
            .Select(item => item.ValueKind == JsonValueKind.String
                ? item.GetString() ?? string.Empty
                : throw new InvalidDataException($"'{name}' must contain only strings."))
            .ToArray();
    }

    private static int? OptionalInt(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number &&
        value.TryGetInt32(out var result) ? result : null;

    private static decimal? OptionalDecimal(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetDecimal() : null;
}
