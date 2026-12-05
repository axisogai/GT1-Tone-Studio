namespace GT1.Editor.Presets.Library;

/// <summary>
/// Applies deterministic in-memory queries to a previously refreshed local index.
/// This service does not access or modify preset files.
/// </summary>
public static class PresetLibraryQueryService
{
    public static PresetLibraryQueryResult Query(
        PresetLibraryIndex index,
        PresetLibraryQuery? query = null,
        IReadOnlySet<string>? selectedPaths = null)
    {
        ArgumentNullException.ThrowIfNull(index);
        query ??= new PresetLibraryQuery();

        if (query.Skip < 0)
            throw new ArgumentOutOfRangeException(nameof(query), "Skip cannot be negative.");
        if (query.Take is < 0)
            throw new ArgumentOutOfRangeException(nameof(query), "Take cannot be negative.");
        if (query.MinimumLength is < 0 || query.MaximumLength is < 0)
            throw new ArgumentOutOfRangeException(nameof(query), "Length filters cannot be negative.");
        if (query.MinimumLength.HasValue && query.MaximumLength.HasValue
            && query.MinimumLength.Value > query.MaximumLength.Value)
            throw new ArgumentException("MinimumLength cannot exceed MaximumLength.", nameof(query));

        var duplicatePaths = index.Files
            .GroupBy(entry => (entry.Length, entry.Sha256))
            .Where(group => group.Count() > 1)
            .SelectMany(group => group)
            .Select(entry => entry.FullPath)
            .ToHashSet(PathComparer());

        IEnumerable<PresetLibraryIndexEntry> filtered = index.Files;

        if (!string.IsNullOrWhiteSpace(query.SearchText))
        {
            var search = query.SearchText.Trim();
            filtered = filtered.Where(entry =>
                entry.FileName.Contains(search, StringComparison.OrdinalIgnoreCase)
                || entry.FullPath.Contains(search, StringComparison.OrdinalIgnoreCase)
                || entry.Sha256.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(query.Extension))
        {
            var extension = query.Extension.Trim();
            if (!extension.StartsWith('.'))
                extension = "." + extension;
            filtered = filtered.Where(entry =>
                string.Equals(Path.GetExtension(entry.FileName), extension,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (query.MinimumLength.HasValue)
            filtered = filtered.Where(entry => entry.Length >= query.MinimumLength.Value);
        if (query.MaximumLength.HasValue)
            filtered = filtered.Where(entry => entry.Length <= query.MaximumLength.Value);
        if (query.DuplicatesOnly == true)
            filtered = filtered.Where(entry => duplicatePaths.Contains(entry.FullPath));
        else if (query.DuplicatesOnly == false)
            filtered = filtered.Where(entry => !duplicatePaths.Contains(entry.FullPath));

        var queryMatched = filtered.ToArray();
        var totalCount = queryMatched.Length;

        if (selectedPaths is not null)
            filtered = queryMatched.Where(entry => selectedPaths.Contains(entry.FullPath));

        var ordered = query.SortBy switch
        {
            PresetLibrarySortField.Name => query.Descending
                ? filtered.OrderByDescending(entry => entry.FileName, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(entry => entry.FullPath, StringComparer.OrdinalIgnoreCase)
                : filtered.OrderBy(entry => entry.FileName, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(entry => entry.FullPath, StringComparer.OrdinalIgnoreCase),
            PresetLibrarySortField.Length => query.Descending
                ? filtered.OrderByDescending(entry => entry.Length).ThenBy(entry => entry.FileName, StringComparer.OrdinalIgnoreCase)
                : filtered.OrderBy(entry => entry.Length).ThenBy(entry => entry.FileName, StringComparer.OrdinalIgnoreCase),
            PresetLibrarySortField.LastModified => query.Descending
                ? filtered.OrderByDescending(entry => entry.LastWriteTimeUtcTicks).ThenBy(entry => entry.FileName, StringComparer.OrdinalIgnoreCase)
                : filtered.OrderBy(entry => entry.LastWriteTimeUtcTicks).ThenBy(entry => entry.FileName, StringComparer.OrdinalIgnoreCase),
            PresetLibrarySortField.Sha256 => query.Descending
                ? filtered.OrderByDescending(entry => entry.Sha256, StringComparer.Ordinal)
                : filtered.OrderBy(entry => entry.Sha256, StringComparer.Ordinal),
            _ => throw new ArgumentOutOfRangeException(nameof(query), "Unknown sort field.")
        };

        var materialized = ordered.ToArray();
        var page = materialized.Skip(query.Skip);
        if (query.Take.HasValue)
            page = page.Take(query.Take.Value);

        return new PresetLibraryQueryResult(page.ToArray(), totalCount, query.Skip, query.Take);
    }

    private static StringComparer PathComparer() =>
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
}