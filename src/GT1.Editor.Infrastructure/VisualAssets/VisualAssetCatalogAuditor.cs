namespace GT1.Editor.Infrastructure.VisualAssets;

public sealed record VisualAssetAuditEntry(
    string AssetId,
    string FileName,
    VisualAssetFileStatus FileStatus,
    PngInspectionStatus? PngStatus,
    uint? Width,
    uint? Height,
    byte? BitDepth,
    byte? ColorType,
    long? FileLength,
    int? ChunkCount,
    string? Message)
{
    public bool IsFileAvailable => FileStatus == VisualAssetFileStatus.Available;
    public bool IsPngValid => PngStatus == PngInspectionStatus.ValidStructure;
}

public sealed record VisualAssetAuditSummary(
    int TotalAssets,
    int AvailableFiles,
    int MissingFiles,
    int InvalidPaths,
    int ValidPngFiles,
    int InvalidPngFiles);

public sealed record VisualAssetCatalogAudit(
    IReadOnlyList<VisualAssetAuditEntry> Entries,
    VisualAssetAuditSummary Summary);

/// <summary>
/// Audits every catalog asset without modifying files. A missing or invalid
/// entry is recorded and does not prevent the remaining assets from being checked.
/// </summary>
public sealed class VisualAssetCatalogAuditor
{
    private readonly VisualAssetPathResolver _pathResolver;
    private readonly PngInspector _pngInspector;

    public VisualAssetCatalogAuditor(
        VisualAssetPathResolver pathResolver,
        PngInspector? pngInspector = null)
    {
        _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        _pngInspector = pngInspector ?? new PngInspector();
    }

    public VisualAssetCatalogAudit Audit(VisualAssetCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var entries = new List<VisualAssetAuditEntry>(catalog.Assets.Count);
        foreach (var asset in catalog.Assets)
        {
            var resolution = _pathResolver.Resolve(asset);
            if (!resolution.IsAvailable || resolution.FullPath is null)
            {
                entries.Add(new VisualAssetAuditEntry(
                    asset.Id, asset.FileName, resolution.Status, null,
                    null, null, null, null, null, null, resolution.Message));
                continue;
            }

            var png = _pngInspector.Inspect(resolution.FullPath);
            entries.Add(new VisualAssetAuditEntry(
                asset.Id, asset.FileName, resolution.Status, png.Status,
                png.Width, png.Height, png.BitDepth, png.ColorType,
                png.FileLength, png.ChunkCount, png.Error));
        }

        var summary = new VisualAssetAuditSummary(
            TotalAssets: entries.Count,
            AvailableFiles: entries.Count(x => x.FileStatus == VisualAssetFileStatus.Available),
            MissingFiles: entries.Count(x => x.FileStatus == VisualAssetFileStatus.Missing),
            InvalidPaths: entries.Count(x => x.FileStatus == VisualAssetFileStatus.InvalidFileName),
            ValidPngFiles: entries.Count(x => x.PngStatus == PngInspectionStatus.ValidStructure),
            InvalidPngFiles: entries.Count(x => x.PngStatus == PngInspectionStatus.Invalid));

        return new VisualAssetCatalogAudit(entries.AsReadOnly(), summary);
    }
}
