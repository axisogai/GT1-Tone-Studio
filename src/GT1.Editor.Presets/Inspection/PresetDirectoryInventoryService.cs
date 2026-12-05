using System.Security.Cryptography;

namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Builds a read-only inventory of files in a local directory.
/// Files are streamed for hashing; their contents are never modified.
/// </summary>
public static class PresetDirectoryInventoryService
{
    public static async Task<PresetDirectoryInventory> ScanAsync(
        string directoryPath,
        string searchPattern = "*",
        bool recursive = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(searchPattern);

        var fullDirectoryPath = Path.GetFullPath(directoryPath);
        if (!Directory.Exists(fullDirectoryPath))
            throw new DirectoryNotFoundException($"Directory not found: {fullDirectoryPath}");

        var option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        var paths = Directory.EnumerateFiles(fullDirectoryPath, searchPattern, option)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var entries = new List<PresetFileInventoryEntry>(paths.Length);
        long totalBytes = 0;

        foreach (var path in paths)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var info = new FileInfo(path);
            await using var stream = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.Read,
                bufferSize: 81920, options: FileOptions.Asynchronous | FileOptions.SequentialScan);

            var hash = await SHA256.HashDataAsync(stream, cancellationToken)
                .ConfigureAwait(false);

            var length = info.Length;
            totalBytes = checked(totalBytes + length);
            entries.Add(new PresetFileInventoryEntry(
                info.Name,
                info.FullName,
                length,
                Convert.ToHexString(hash)));
        }

        var duplicateGroups = entries
            .GroupBy(entry => (entry.Length, entry.Sha256))
            .Where(group => group.Count() > 1)
            .Select(group => (IReadOnlyList<string>)group
                .Select(entry => entry.FullPath)
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToArray())
            .ToArray();

        return new PresetDirectoryInventory(
            fullDirectoryPath,
            DateTimeOffset.UtcNow,
            entries.Count,
            totalBytes,
            entries,
            duplicateGroups);
    }
}
