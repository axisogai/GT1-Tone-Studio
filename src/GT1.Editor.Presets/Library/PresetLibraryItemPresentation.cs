namespace GT1.Editor.Presets.Library;

/// <summary>
/// UI-neutral presentation data for one indexed preset file.
/// </summary>
public sealed record PresetLibraryItemPresentation(
    string FullPath,
    string FileName,
    string RelativeFolder,
    string Extension,
    long Length,
    string SizeLabel,
    DateTimeOffset LastModifiedUtc,
    string Sha256,
    bool IsDuplicate,
    int DuplicateCount,
    bool IsSelected);

/// <summary>
/// A folder and its visible preset items.
/// </summary>
public sealed record PresetLibraryGroupPresentation(
    string Folder,
    IReadOnlyList<PresetLibraryItemPresentation> Items);

/// <summary>
/// Presentation result for a queried page of the local preset library.
/// </summary>
public sealed record PresetLibraryPresentationResult(
    IReadOnlyList<PresetLibraryItemPresentation> Items,
    IReadOnlyList<PresetLibraryGroupPresentation> Groups,
    int TotalCount,
    int Skip,
    int? Take,
    bool IsGroupedByFolder);
