using GT1.Editor.Core.Models;

namespace GT1.Editor.Effects.Catalog;

public sealed record CatalogLoadResult(
    string SchemaVersion,
    string Manufacturer,
    string Model,
    string Status,
    IReadOnlyList<EffectDefinition> Effects,
    IReadOnlyList<CatalogBlockFamily> BlockFamilies,
    IReadOnlyList<string> Warnings);

public sealed record CatalogBlockFamily(string Id, string Label, string Kind, string Status);
