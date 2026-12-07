using GT1.Editor.Core.Models;

namespace GT1.Editor.Core.Presentation;

/// <summary>
/// Resolves a preset block's visual color against explicit catalog metadata.
/// Unknown IDs and ambiguous block families safely fall back to black.
/// </summary>
public static class PedalColorBlockResolver
{
    public static PedalColorPresentation Resolve(
        EffectBlock block,
        IReadOnlyCollection<EffectDefinition> catalog)
    {
        ArgumentNullException.ThrowIfNull(block);
        ArgumentNullException.ThrowIfNull(catalog);

        var effectId = NormalizeId(block.EffectId);
        var definition = catalog.FirstOrDefault(effect =>
            string.Equals(effect.Id, effectId, StringComparison.OrdinalIgnoreCase)
            || string.Equals(NormalizeId(effect.DisplayName), effectId, StringComparison.OrdinalIgnoreCase));

        if (definition is null)
        {
            var blockDefinitions = catalog.Where(effect =>
                effect.SupportedBlocks.Contains(block.BlockId, StringComparer.OrdinalIgnoreCase)
                && effect.CategoryKey == "drive-distortion").ToArray();

            if (blockDefinitions.Length == 1)
                definition = blockDefinitions[0];
        }

        if (definition is null)
            return PedalColorResolver.Resolve((string?)null);

        var selectedType = definition.CategoryKey == "drive-distortion"
            ? NormalizeDriveType(block.EffectId)
            : null;

        return PedalColorResolver.Resolve(definition, selectedType);
    }

    private static string NormalizeId(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : new string(value.Trim().ToUpperInvariant()
                .Select(character => char.IsLetterOrDigit(character) ? character : '_')
                .ToArray()).Trim('_');

    private static string? NormalizeDriveType(string? value) =>
        NormalizeId(value) switch
        {
            "TUBE_SCREAM" => "T-SCREAM",
            "OD_1" => "OD-1",
            _ => value
        };
}
