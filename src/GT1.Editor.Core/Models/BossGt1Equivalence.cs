namespace GT1.Editor.Core.Models;

public sealed record BossGt1Equivalence(
    string Pedal,
    string Gt1EffectName,
    string Gt1Block,
    string Category,
    string Description,
    string AssociationType,
    string? VisualAssetId,
    string VisualAssetStatus,
    string? VisualAssetFileName = null,
    string? InboxCandidateFileName = null);

public sealed record BossGt1EquivalenceCatalog(
    string SchemaVersion,
    string Title,
    IReadOnlyList<BossGt1Equivalence> Entries,
    IReadOnlyList<string> Warnings);
