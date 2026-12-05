using GT1.Editor.Presets.Library;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetLibraryIndexServiceTests
{
    [Fact]
    public async Task FirstRefreshHashesFilesAndSecondRefreshReusesHashes()
    {
        var root = CreateTemporaryDirectory();
        var indexPath = Path.Combine(root, "library", "index.json");
        var presetPath = Path.Combine(root, "A.TSL");

        try
        {
            await File.WriteAllBytesAsync(presetPath, [0x10, 0x20, 0x30]);

            var first = await PresetLibraryIndexService.RefreshAsync(root, indexPath, "*.TSL");
            var second = await PresetLibraryIndexService.RefreshAsync(root, indexPath, "*.TSL");

            Assert.Equal(1, first.HashedFileCount);
            Assert.Equal(0, first.ReusedHashCount);
            Assert.Equal(0, second.HashedFileCount);
            Assert.Equal(1, second.ReusedHashCount);
            Assert.Equal(first.Index.Files[0].Sha256, second.Index.Files[0].Sha256);
            Assert.True(File.Exists(indexPath));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task RefreshHashesNewAndChangedFilesAndDropsRemovedFiles()
    {
        var root = CreateTemporaryDirectory();
        var indexPath = Path.Combine(root, "index.json");
        var firstPath = Path.Combine(root, "first.TSL");
        var secondPath = Path.Combine(root, "second.TSL");

        try
        {
            await File.WriteAllBytesAsync(firstPath, [0x01]);
            var first = await PresetLibraryIndexService.RefreshAsync(root, indexPath, "*.TSL");
            await File.WriteAllBytesAsync(secondPath, [0x02, 0x03]);
            File.SetLastWriteTimeUtc(firstPath, DateTime.UtcNow.AddMinutes(2));

            var updated = await PresetLibraryIndexService.RefreshAsync(root, indexPath, "*.TSL");

            Assert.Equal(2, updated.HashedFileCount);
            Assert.Equal(0, updated.ReusedHashCount);
            Assert.Equal(2, updated.Index.Files.Count);
            Assert.Equal(2, updated.Inventory.TotalFiles);

            File.Delete(secondPath);
            var afterDelete = await PresetLibraryIndexService.RefreshAsync(root, indexPath, "*.TSL");
            Assert.Single(afterDelete.Index.Files);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task DoesNotIndexItsOwnIndexFile()
    {
        var root = CreateTemporaryDirectory();
        var indexPath = Path.Combine(root, "library-index.json");

        try
        {
            await File.WriteAllBytesAsync(Path.Combine(root, "A.TSL"), [0x01]);
            var result = await PresetLibraryIndexService.RefreshAsync(root, indexPath);

            Assert.Single(result.Index.Files);
            Assert.Equal("A.TSL", result.Index.Files[0].FileName);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task HonorsCancellationWithoutReplacingExistingIndex()
    {
        var root = CreateTemporaryDirectory();
        var indexPath = Path.Combine(root, "index.json");

        try
        {
            await File.WriteAllBytesAsync(Path.Combine(root, "A.TSL"), [0x01]);
            await PresetLibraryIndexService.RefreshAsync(root, indexPath, "*.TSL");
            var original = await File.ReadAllTextAsync(indexPath);

            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                PresetLibraryIndexService.RefreshAsync(
                    root, indexPath, "*.TSL", cancellationToken: cancellation.Token));

            Assert.Equal(original, await File.ReadAllTextAsync(indexPath));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), $"gt1-library-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }
}
