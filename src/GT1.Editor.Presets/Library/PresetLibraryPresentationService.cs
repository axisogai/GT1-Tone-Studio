namespace GT1.Editor.Presets.Library;

/// <summary>
/// Converts indexed/query results into UI-neutral rows and optional folder groups.
/// It never opens, parses, or modifies preset source files.
/// </summary>
public static class PresetLibraryPresentationService
{
    public static PresetLibraryPresentationResult Build(
        PresetLibraryIndex index,
        PresetLibraryQuery? query = null,
        IReadOnlySet<string>? selectedPaths = null,
        bool groupByFolder = true)
    {
        ArgumentNullException.ThrowIfNull(index);

        var result = PresetLibraryQueryService.Query(index, query, selectedPaths);
        var totalMatchingCount = selectedPaths is null
            ? result.TotalCount
            : PresetLibraryQueryService.Query(index, query).TotalCount;

        var duplicateCounts = index.Files
            .GroupBy(entry => (entry.Length, entry.Sha256))
            .Where(group => group.Count() > 1)
            .SelectMany(group => group.Select(entry => new
            {
                entry.FullPath,
                Count = group.Count()
            }))
            .ToDictionary(item => item.FullPath, item => item.Count, PathComparer());

        var rows = result.Items.Select(entry =>
        {
            var relativeFolder = GetRelativeFolder(index.DirectoryPath, entry.FullPath);
            var duplicateCount = duplicateCounts.TryGetValue(entry.FullPath, out var count) ? count : 0;
            var modified = new DateTimeOffset(
                new DateTime(entry.LastWriteTimeUtcTicks, DateTimeKind.Utc));

            return new PresetLibraryItemPresentation(
                entry.FullPath,
                entry.FileName,
                relativeFolder,
                Path.GetExtension(entry.FileName),
                entry.Length,
                FormatSize(entry.Length),
                modified,
                entry.Sha256,
                duplicateCount > 1,
                duplicateCount,
                selectedPaths?.Contains(entry.FullPath) == true);
        }).ToArray();

        var groups = groupByFolder
            ? rows.GroupBy(row => row.RelativeFolder, PathComparer())
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
                .Select(group => new PresetLibraryGroupPresentation(
                    group.Key,
                    group.OrderBy(row => row.FileName, StringComparer.OrdinalIgnoreCase)
                        .ThenBy(row => row.FullPath, StringComparer.OrdinalIgnoreCase)
                        .ToArray()))
                .ToArray()
            : Array.Empty<PresetLibraryGroupPresentation>();

        return new PresetLibraryPresentationResult(
            rows,
            groups,
            totalMatchingCount,
            result.Skip,
            result.Take,
            groupByFolder);
    }

    private static string GetRelativeFolder(string rootDirectory, string filePath)
    {
        var relativePath = Path.GetRelativePath(rootDirectory, filePath);
        var folder = Path.GetDirectoryName(relativePath);
        return string.IsNullOrEmpty(folder) ? "." : folder;
    }

    private static string FormatSize(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double size = bytes;
        var unit = 0;

        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return unit == 0
            ? $"{bytes:N0} {units[unit]}"
            : $"{size:0.##} {units[unit]}";
    }

    private static StringComparer PathComparer() =>
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
}