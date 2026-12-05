using GT1.Editor.Core.Models;

namespace GT1.Editor.Core.Presentation;

/// <summary>
/// Pure presentation projection of a preset. It never mutates or enriches domain data.
/// </summary>
public sealed record StudioBlockProjection(
    int Position,
    string BlockId,
    string DisplayName,
    string EffectLabel,
    bool? Enabled,
    string EnabledLabel,
    int ParameterCount,
    bool IsSelected);

public static class StudioViewProjection
{
    public static IReadOnlyList<StudioBlockProjection> Build(
        PresetDocument document,
        string? selectedBlockId = null)
    {
        ArgumentNullException.ThrowIfNull(document);

        return document.Blocks
            .Select((block, index) => new StudioBlockProjection(
                Position: index + 1,
                BlockId: block.BlockId,
                DisplayName: block.BlockId,
                EffectLabel: string.IsNullOrWhiteSpace(block.EffectId)
                    ? "Tipo não identificado"
                    : block.EffectId,
                Enabled: block.Enabled,
                EnabledLabel: block.Enabled switch
                {
                    true => "ON",
                    false => "OFF",
                    null => "Não informado"
                },
                ParameterCount: block.Parameters.Count,
                IsSelected: selectedBlockId is not null
                    && string.Equals(block.BlockId, selectedBlockId, StringComparison.Ordinal)))
            .ToArray();
    }
}
