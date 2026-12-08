namespace GT1.Editor.Infrastructure.VisualAssets;

public enum VisualAssetFileStatus
{
    Available,
    Missing,
    InvalidFileName,
    UnsupportedFormat
}

public enum VisualAssetImageFormat
{
    Png,
    Webp
}

public sealed record VisualAssetFileResolution(
    VisualAsset Asset,
    VisualAssetFileStatus Status,
    string? FullPath,
    string? Message,
    VisualAssetImageFormat? Format = null)
{
    public bool IsAvailable => Status == VisualAssetFileStatus.Available;
}

/// <summary>
/// Resolves catalogued PNG/WebP image files beneath one explicitly configured
/// directory. It uses only the manifest filename, never an arbitrary source path.
/// Resolution does not decode, modify, or load image contents.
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
            !string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal))
        {
            return Invalid(asset, "Asset filename must be a single filename without directory components.");
        }

        var extension = Path.GetExtension(fileName);
        var format = extension.Equals(".png", StringComparison.OrdinalIgnoreCase)
            ? VisualAssetImageFormat.Png
            : extension.Equals(".webp", StringComparison.OrdinalIgnoreCase)
                ? VisualAssetImageFormat.Webp
                : (VisualAssetImageFormat?)null;
        if (format is null)
            return new VisualAssetFileResolution(asset, VisualAssetFileStatus.UnsupportedFormat,
                null, "Only PNG and WebP assets are supported by the catalog resolver.");

        string candidate;
        try
        {
            candidate = Path.GetFullPath(Path.Combine(_assetRoot, fileName));
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return Invalid(asset, "Asset filename could not be resolved safely.");
        }

        if (!candidate.StartsWith(_assetRootWithSeparator, _pathComparison))
            return Invalid(asset, "Resolved asset path is outside the configured asset directory.");

        return File.Exists(candidate)
            ? new VisualAssetFileResolution(asset, VisualAssetFileStatus.Available, candidate, null, format)
            : new VisualAssetFileResolution(asset, VisualAssetFileStatus.Missing, candidate,
                "Asset file was not found; the view should use its generic fallback.", format);
    }

    private static VisualAssetFileResolution Invalid(VisualAsset asset, string message) =>
        new(asset, VisualAssetFileStatus.InvalidFileName, null, message);
}
