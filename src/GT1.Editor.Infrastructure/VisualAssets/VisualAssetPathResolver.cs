namespace GT1.Editor.Infrastructure.VisualAssets;

public enum VisualAssetFileStatus
{
    Available,
    Missing,
    InvalidFileName
}

public sealed record VisualAssetFileResolution(
    VisualAsset Asset,
    VisualAssetFileStatus Status,
    string? FullPath,
    string? Message)
{
    public bool IsAvailable => Status == VisualAssetFileStatus.Available;
}

/// <summary>
/// Resolves catalogued image files beneath one explicitly configured directory.
/// It uses only the manifest filename, never an arbitrary manifest source path.
/// This service is read-only and does not load or modify image contents.
/// </summary>
public sealed class VisualAssetPathResolver
{
    private readonly string _assetRoot;
    private readonly string _assetRootWithSeparator;
    private readonly StringComparison _pathComparison;

    public VisualAssetPathResolver(string assetRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assetRoot);
        _assetRoot = Path.GetFullPath(assetRoot);
        _assetRootWithSeparator = Path.EndsInDirectorySeparator(_assetRoot)
            ? _assetRoot
            : _assetRoot + Path.DirectorySeparatorChar;
        _pathComparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
    }

    public VisualAssetFileResolution Resolve(VisualAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);

        var fileName = asset.FileName;
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName is "." or ".." ||
            fileName.Contains('/') ||
            fileName.IndexOf((char)92) >= 0 ||
            !string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal) ||
            !string.Equals(Path.GetExtension(fileName), ".png", StringComparison.OrdinalIgnoreCase))
        {
            return new VisualAssetFileResolution(
                asset, VisualAssetFileStatus.InvalidFileName, null,
                "Asset filename must be a single PNG filename without directory components.");
        }

        string candidate;
        try
        {
            candidate = Path.GetFullPath(Path.Combine(_assetRoot, fileName));
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return new VisualAssetFileResolution(
                asset, VisualAssetFileStatus.InvalidFileName, null,
                "Asset filename could not be resolved safely.");
        }

        if (!candidate.StartsWith(_assetRootWithSeparator, _pathComparison))
        {
            return new VisualAssetFileResolution(
                asset, VisualAssetFileStatus.InvalidFileName, null,
                "Resolved asset path is outside the configured asset directory.");
        }

        return File.Exists(candidate)
            ? new VisualAssetFileResolution(asset, VisualAssetFileStatus.Available, candidate, null)
            : new VisualAssetFileResolution(
                asset, VisualAssetFileStatus.Missing, candidate,
                "Asset file was not found; the view should use its generic fallback.");
    }
}
