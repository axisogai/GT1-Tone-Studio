namespace GT1.Editor.Presets.Library;

/// <summary>
/// Versioned cache of local preset file metadata and SHA-256 hashes.
/// </summary>
public sealed record PresetLibraryIndex(
    int SchemaVersion,
    string DirectoryPath,
    string SearchPattern,
    bool Recursive,
    DateTimeOffset UpdatedAtUtc,
    IReadOnlyList<PresetLibraryIndexEntry> Files);

/// <summary>
/// Cached identity metadata for one file. LastWriteTimeUtcTicks and Length are
/// used as a fast cache key; a changed key forces a fresh content hash.
/// </summary>
public sealed record PresetLibraryIndexEntry(
    string FullPath,
    string FileName,
    long Length,
    long LastWriteTimeUtcTicks,
    string Sha256);

/// <summary>
/// Result of refreshing an index and rebuilding the duplicate-aware inventory.
/// </summary>
public sealed record PresetLibraryIndexUpdateResult(
    PresetLibraryIndex Index,
    global::GT1.Editor.Presets.Inspection.PresetDirectoryInventory Inventory,
    int HashedFileCount,
    int ReusedHashCount);
