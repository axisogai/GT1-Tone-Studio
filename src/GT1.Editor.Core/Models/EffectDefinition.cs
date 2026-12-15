namespace GT1.Editor.Core.Models;

public sealed record EffectDefinition(
    string Id,
    string DisplayName,
    IReadOnlyList<string> SupportedBlocks,
    IReadOnlyList<ParameterDefinition> Parameters,
    string EvidenceStatus = "unverified",
    string? CategoryKey = null);

public sealed record EffectBlock(
    string BlockId,
    string? EffectId,
    bool? Enabled,
    IReadOnlyDictionary<string, ParameterValue> Parameters,
    IReadOnlyList<RawRecord> UnparsedRecords);
