using System.Security.Cryptography;
using System.Text.Json;
using GT1.Editor.Presets.Inspection;

namespace GT1.Editor.Presets.Library;

/// <summary>
/// Maintains a persistent local index. Preset files are only opened for reading;
/// the JSON index is replaced atomically after a complete successful scan.
/// </summary>
public static class PresetLibraryIndexService
{
    private const int CurrentSchemaVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static async Task<PresetLibraryIndexUpdateResult> RefreshAsync(
        string directoryPath,
        string indexFilePath,
        string searchPattern = "*",
        bool recursive = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(indexFilePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(searchPattern);

        var root = Path.GetFullPath(directoryPath);
        var indexPath = Path.GetFullPath(indexFilePath);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException($"Directory not found: {root}");

        var previous = await ReadIndexIfCompatibleAsync(
            indexPath, root, searchPattern, recursive, cancellationToken).ConfigureAwait(false);

        var previousByPath = (previous?.Files ?? [])
            .ToDictionary(entry => Path.GetFullPath(entry.FullPath), PathComparer());

        var paths = Directory.EnumerateFiles(
                root,
                searchPattern,
                recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)
            .Where(path => !PathComparer().Equals(Path.GetFullPath(path), indexPath))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var entries = new List<PresetLibraryIndexEntry>(paths.Length);
        var hashedCount = 0;
        var reusedCount = 0;

        foreach (var path in paths)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var fullPath = Path.GetFullPath(path);
            var before = new FileInfo(fullPath);
            var length = before.Length;
            var lastWriteTicks = before.LastWriteTimeUtc.Ticks;

            if (previousByPath.TryGetValue(fullPath, out var cached)
                && cached.Length == length
                && cached.LastWriteTimeUtcTicks == lastWriteTicks)
            {
                entries.Add(cached with { FileName = before.Name });
                reusedCount++;
                continue;
            }

            await using var stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 81920,
                options: FileOptions.Asynchronous | FileOptions.SequentialScan);

            var hash = Convert.ToHexString(
                await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false));

            var after = new FileInfo(fullPath);
            if (after.Length != length || after.LastWriteTimeUtc.Ticks != lastWriteTicks)
                throw new IOException($"File changed while being indexed: {fullPath}");

            entries.Add(new PresetLibraryIndexEntry(
                fullPath, after.Name, length, lastWriteTicks, hash));
            hashedCount++;
        }

        cancellationToken.ThrowIfCancellationRequested();

        var index = new PresetLibraryIndex(
            CurrentSchemaVersion,
            root,
            searchPattern,
            recursive,
            DateTimeOffset.UtcNow,
            entries);

        var inventoryEntries = entries
            .Select(entry => new PresetFileInventoryEntry(
                entry.FileName, entry.FullPath, entry.Length, entry.Sha256))
            .ToArray();

        var duplicateGroups = inventoryEntries
            .GroupBy(entry => (entry.Length, entry.Sha256))
            .Where(group => group.Count() > 1)
            .Select(group => (IReadOnlyList<string>)group
                .Select(entry => entry.FullPath)
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToArray())
            .ToArray();

        var inventory = new PresetDirectoryInventory(
            root,
            index.UpdatedAtUtc,
            inventoryEntries.Length,
            inventoryEntries.Sum(entry => entry.Length),
            inventoryEntries,
            duplicateGroups);

        await WriteIndexAtomicallyAsync(index, indexPath, cancellationToken)
            .ConfigureAwait(false);

        return new PresetLibraryIndexUpdateResult(
            index, inventory, hashedCount, reusedCount);
    }

    private static async Task<PresetLibraryIndex?> ReadIndexIfCompatibleAsync(
        string indexPath,
        string root,
        string searchPattern,
        bool recursive,
        CancellationToken cancellationToken)
    {
        if (!File.Exists(indexPath))
            return null;

        try
        {
            await using var stream = new FileStream(
                indexPath, FileMode.Open, FileAccess.Read, FileShare.Read,
                81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
            var index = await JsonSerializer.DeserializeAsync<PresetLibraryIndex>(
                stream, JsonOptions, cancellationToken).ConfigureAwait(false);

            return index is
                {
                    SchemaVersion: CurrentSchemaVersion,
                    Files: not null
                }
                && PathComparer().Equals(Path.GetFullPath(index.DirectoryPath), root)
                && string.Equals(index.SearchPattern, searchPattern, StringComparison.Ordinal)
                && index.Recursive == recursive
                    ? index
                    : null;
        }
        catch (JsonException)
        {
            return null;
        }
        catch (IOException) when (!cancellationToken.IsCancellationRequested)
        {
            return null;
        }
    }

    private static async Task WriteIndexAtomicallyAsync(
        PresetLibraryIndex index,
        string indexPath,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(indexPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var temporaryPath = indexPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await using (var stream = new FileStream(
                temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                81920, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await JsonSerializer.SerializeAsync(
                    stream, index, JsonOptions, cancellationToken).ConfigureAwait(false);
                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, indexPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private static StringComparer PathComparer() =>
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
}
