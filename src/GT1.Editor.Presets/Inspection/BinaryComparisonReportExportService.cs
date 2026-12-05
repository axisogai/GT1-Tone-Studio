using System.Text;

namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Exports a comparison report to a user-selected local path.
/// This service writes report files only; it never writes to preset inputs.
/// </summary>
public static class BinaryComparisonReportExportService
{
    public static async Task ExportJsonAsync(
        BinaryComparisonReport report,
        string destinationPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath);

        var json = BinaryComparisonReportFormatter.ToJson(report);
        await File.WriteAllTextAsync(
            destinationPath, json, new UTF8Encoding(false), cancellationToken)
            .ConfigureAwait(false);
    }

    public static async Task ExportTextAsync(
        BinaryComparisonReport report,
        string destinationPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath);

        var text = BinaryComparisonReportFormatter.ToText(report);
        await File.WriteAllTextAsync(
            destinationPath, text, new UTF8Encoding(false), cancellationToken)
            .ConfigureAwait(false);
    }
}
