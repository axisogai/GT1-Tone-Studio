namespace GT1.Editor.Presets.Library;

public enum PresetLibrarySortField
{
    Name,
    Length,
    LastModified,
    Sha256
}

/// <summary>
/// Search, filtering, sorting and paging options for the local preset library.
/// </summary>
public sealed record PresetLibraryQuery
{
    public string? SearchText { get; init; }
    public string? Extension { get; init; }
    public bool? DuplicatesOnly { get; init; }
    public long? MinimumLength { get; init; }
    public long? MaximumLength { get; init; }
    public PresetLibrarySortField SortBy { get; init; } = PresetLibrarySortField.Name;
    public bool Descending { get; init; }
    public int Skip { get; init; }
    public int? Take { get; init; }
}

/// <summary>
/// Page of matching library entries. TotalCount is measured before paging.
/// </summary>
public sealed record PresetLibraryQueryResult(
    IReadOnlyList<PresetLibraryIndexEntry> Items,
    int TotalCount,
    int Skip,
    int? Take);
