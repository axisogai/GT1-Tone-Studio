using GT1.Editor.Presets.Inspection;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetDirectoryInventoryServiceTests
{
    [Fact]
    public async Task InventoriesFilesAndDetectsExactDuplicates()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"gt1-inventory-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var a = Path.Combine(directory, "A.TSL");
        var b = Path.Combine(directory, "B.TSL");
        var c = Path.Combine(directory, "C.TSL");
        byte[] shared = [0x01, 0x02, 0x03];

        try
        {
            await File.WriteAllBytesAsync(a, shared);
            await File.WriteAllBytesAsync(b, shared);
            await File.WriteAllBytesAsync(c, [0x04, 0x05]);

            var inventory = await PresetDirectoryInventoryService.ScanAsync(directory);

            Assert.Equal(3, inventory.TotalFiles);
            Assert.Equal(8, inventory.TotalBytes);
            Assert.Equal(new[] { "A.TSL", "B.TSL", "C.TSL" },
                inventory.Files.Select(file => file.FileName));
            Assert.Single(inventory.DuplicateGroups);
            Assert.Equal(2, inventory.DuplicateGroups[0].Count);
            Assert.Contains(a, inventory.DuplicateGroups[0]);
            Assert.Contains(b, inventory.DuplicateGroups[0]);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task SupportsSearchPatternAndRecursiveScan()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"gt1-inventory-{Guid.NewGuid():N}");
        var nested = Path.Combine(directory, "Nested");
        Directory.CreateDirectory(nested);

        try
        {
            await File.WriteAllBytesAsync(Path.Combine(directory, "one.TSL"), [0x01]);
            await File.WriteAllBytesAsync(Path.Combine(directory, "notes.txt"), [0x02]);
            await File.WriteAllBytesAsync(Path.Combine(nested, "two.TSL"), [0x03]);

            var topOnly = await PresetDirectoryInventoryService.ScanAsync(directory, "*.TSL");
            var recursive = await PresetDirectoryInventoryService.ScanAsync(
                directory, "*.TSL", recursive: true);

            Assert.Single(topOnly.Files);
            Assert.Equal(2, recursive.Files.Count);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task RejectsMissingDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        await Assert.ThrowsAsync<DirectoryNotFoundException>(
            () => PresetDirectoryInventoryService.ScanAsync(path));
    }

    [Fact]
    public async Task HonorsCancellationBeforeScanning()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var directory = Path.GetTempPath();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => PresetDirectoryInventoryService.ScanAsync(
                directory, cancellationToken: cancellation.Token));
    }
}
