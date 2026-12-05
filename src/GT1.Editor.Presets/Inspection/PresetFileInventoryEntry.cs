namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Metadata and content hash for one local file included in an inventory.
/// </summary>
public sealed record PresetFileInventoryEntry(
    string FileName,
    string FullPath,
    long Length,
    string Sha256);
