namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Reads a preset file from local storage and inspects its raw bytes.
/// The source file is opened read-only and is never modified.
/// </summary>
public static class PresetFileInspectionService
{
    public static async Task<BinaryInspectionReport> InspectFileAsync(
        string filePath,
        int maxDumpBytes = 256,
        int bytesPerLine = 16,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var bytes = await File.ReadAllBytesAsync(filePath, cancellationToken)
            .ConfigureAwait(false);

        cancellationToken.ThrowIfCancellationRequested();

        return PresetBinaryInspector.Inspect(bytes, maxDumpBytes, bytesPerLine);
    }
}
