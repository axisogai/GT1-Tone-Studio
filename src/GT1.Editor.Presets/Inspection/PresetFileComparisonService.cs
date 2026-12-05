namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Compares two local files opened for reading. Neither file is modified.
/// </summary>
public static class PresetFileComparisonService
{
    public static async Task<BinaryComparisonReport> CompareFilesAsync(
        string leftPath,
        string rightPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(leftPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(rightPath);

        cancellationToken.ThrowIfCancellationRequested();

        var leftBytes = await File.ReadAllBytesAsync(leftPath, cancellationToken)
            .ConfigureAwait(false);
        var rightBytes = await File.ReadAllBytesAsync(rightPath, cancellationToken)
            .ConfigureAwait(false);

        cancellationToken.ThrowIfCancellationRequested();

        return PresetBinaryComparer.Compare(leftBytes, rightBytes);
    }
}
