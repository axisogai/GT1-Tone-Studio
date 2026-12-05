namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Summary of a directory scan. Duplicate groups contain files with identical length and SHA-256.
/// </summary>
public sealed record PresetDirectoryInventory(
    string DirectoryPath,
    DateTimeOffset GeneratedAtUtc,
    long TotalFiles,
    long TotalBytes,
    IReadOnlyList<PresetFileInventoryEntry> Files,
    IReadOnlyList<IReadOnlyList<string>> DuplicateGroups);
