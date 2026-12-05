using System.Text;

namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Writes inventory reports to a selected local destination. Source preset files are read-only.
/// </summary>
public static class PresetDirectoryInventoryExportService
{
    public static async Task ExportJsonAsync(
        PresetDirectoryInventory inventory,
        string destinationPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath);

        await File.WriteAllTextAsync(
            destinationPath,
            PresetDirectoryInventoryFormatter.ToJson(inventory),
            new UTF8Encoding(false),
            cancellationToken).ConfigureAwait(false);
    }

    public static async Task ExportTextAsync(
        PresetDirectoryInventory inventory,
        string destinationPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath);

        await File.WriteAllTextAsync(
            destinationPath,
            PresetDirectoryInventoryFormatter.ToText(inventory),
            new UTF8Encoding(false),
            cancellationToken).ConfigureAwait(false);
    }
}
