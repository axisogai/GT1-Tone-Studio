using System.Text.Json;
using GT1.Editor.Core.Models;

namespace GT1.Editor.Effects.Catalog;

/// <summary>Loads the owner-provided BOSS pedal to GT-1 effect cross-reference.</summary>
public sealed class BossGt1EquivalenceCatalogLoader
{
    private static readonly HashSet<string> AssociationTypes =
        new(StringComparer.Ordinal)
        { "userReference", "functional", "exactName" };

    public BossGt1EquivalenceCatalog Load(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Equivalence catalog root must be an object.");

        var schemaVersion = RequiredString(root, "schemaVersion");
        var title = RequiredString(root, "title");
        var entriesElement = RequiredArray(root, "entries");
        var entries = new List<BossGt1Equivalence>();
        foreach (var item in entriesElement.EnumerateArray())
        {
            var association = RequiredString(item, "associationType");
            if (!AssociationTypes.Contains(association))
                throw new InvalidDataException($"Unknown association type '{association}'.");
            var imageFileName = OptionalString(item, "visualAssetFileName");
            if (imageFileName is not null &&
                (imageFileName is "." or ".." ||
                 imageFileName.Contains('/') ||
                 imageFileName.IndexOf((char)92) >= 0 ||
                 !string.Equals(Path.GetFileName(imageFileName), imageFileName, StringComparison.Ordinal) ||
                 !Path.GetExtension(imageFileName).Equals(".png", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException($"Invalid visual asset filename '{imageFileName}'.");
            var inboxCandidateFileName = OptionalString(item, "inboxCandidateFileName");
            if (inboxCandidateFileName is not null &&
                (inboxCandidateFileName is "." or ".." ||
                 inboxCandidateFileName.Contains('/') ||
                 inboxCandidateFileName.IndexOf((char)92) >= 0 ||
                 !string.Equals(Path.GetFileName(inboxCandidateFileName), inboxCandidateFileName, StringComparison.Ordinal) ||
                 !Path.GetExtension(inboxCandidateFileName).Equals(".png", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException($"Invalid inbox candidate filename '{inboxCandidateFileName}'.");
            entries.Add(new BossGt1Equivalence(
                RequiredString(item, "pedal"),
                RequiredString(item, "gt1EffectName"),
                RequiredString(item, "gt1Block"),
                RequiredString(item, "category"),
                RequiredString(item, "description"),
                association,
                OptionalString(item, "visualAssetId"),
                RequiredString(item, "visualAssetStatus"),
                imageFileName,
                inboxCandidateFileName));
        }

        if (entries.Count == 0)
            throw new InvalidDataException("Equivalence catalog must contain at least one entry.");

        var duplicate = entries.GroupBy(x => (x.Pedal, x.Gt1EffectName, x.Gt1Block))
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new InvalidDataException($"Duplicate pedal/effect mapping '{duplicate.Key}'.");

        var warnings = new List<string>();
        if (root.TryGetProperty("integrationRules", out var rules) && rules.ValueKind == JsonValueKind.Array)
            warnings.AddRange(rules.EnumerateArray()
                .Where(x => x.ValueKind == JsonValueKind.String)
                .Select(x => x.GetString()!));

        return new BossGt1EquivalenceCatalog(schemaVersion, title, entries, warnings);
    }

    private static JsonElement RequiredArray(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Array
            ? value : throw new InvalidDataException($"'{name}' must be an array.");

    private static string RequiredString(JsonElement parent, string name) =>
        OptionalString(parent, name) is { Length: > 0 } value
            ? value : throw new InvalidDataException($"Missing or invalid string '{name}'.");

    private static string? OptionalString(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() : null;
}
