namespace GT1.Editor.Infrastructure.VisualAssets;

public sealed record VisualAsset(
    string Id,
    string FileName,
    string SourcePath,
    string Category,
    string View,
    string AuditStatus);

public sealed record VisualAssetBinding(
    string AssetId,
    string? TargetBlockId,
    string? TargetEffectTypeId,
    string Relationship,
    string ApprovalStatus,
    string ViewPreference,
    IReadOnlyList<string> SourceEvidence)
{
    public bool IsSelectable => ApprovalStatus == "approved";
}

public sealed record VisualAssetCatalog(
    string SchemaVersion,
    IReadOnlyList<VisualAsset> Assets,
    IReadOnlyDictionary<string, string> Fallbacks,
    IReadOnlyList<VisualAssetBinding> Bindings,
    IReadOnlyList<string> Warnings);
