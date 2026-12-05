namespace GT1.Editor.Presets.Parsing;

/// <summary>
/// Reads a local preset file and delegates interpretation to the supplied parser.
/// The source is only read; this service has no save or device-transport operation.
/// </summary>
public static class PresetFileImportService
{
    public static async Task<PresetParseResult> ImportFileAsync(
        string filePath,
        IPresetParser parser,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(parser);
        cancellationToken.ThrowIfCancellationRequested();

        var bytes = await File.ReadAllBytesAsync(filePath, cancellationToken)
            .ConfigureAwait(false);

        cancellationToken.ThrowIfCancellationRequested();

        return parser.Parse(bytes);
    }
}
