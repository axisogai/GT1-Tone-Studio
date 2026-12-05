using System.Text;
using GT1.Editor.Presets.Inspection;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetDirectoryInventoryFormatterTests
{
    private static PresetDirectoryInventory CreateInventory() =>
        new(
            @"C:\Presets",
            DateTimeOffset.Parse("2026-12-05T12:00:00Z"),
            2,
            6,
            [
                new PresetFileInventoryEntry("A.TSL", @"C:\Presets\A.TSL", 3, "AABB"),
                new PresetFileInventoryEntry("B.TSL", @"C:\Presets\B.TSL", 3, "AABB")
            ],
            [[@"C:\Presets\A.TSL", @"C:\Presets\B.TSL"]]);

    [Fact]
    public void JsonContainsInventoryAndDuplicateData()
    {
        var json = PresetDirectoryInventoryFormatter.ToJson(CreateInventory());

        Assert.Contains("\"totalFiles\": 2", json);
        Assert.Contains("\"totalBytes\": 6", json);
        Assert.Contains("\"duplicateGroups\"", json);
        Assert.Contains("A.TSL", json);
    }

    [Fact]
    public void TextContainsFilesAndDuplicateDisclaimer()
    {
        var text = PresetDirectoryInventoryFormatter.ToText(CreateInventory());

        Assert.Contains("GT-1 PRESET DIRECTORY INVENTORY", text);
        Assert.Contains("Group 1:", text);
        Assert.Contains("SHA256: AABB", text);
        Assert.Contains("preset data is not decoded", text);
    }

    [Fact]
    public async Task ExportWritesUtf8WithoutBom()
    {
        var path = Path.Combine(Path.GetTempPath(), $"gt1-inventory-{Guid.NewGuid():N}.json");
        try
        {
            await PresetDirectoryInventoryExportService.ExportJsonAsync(CreateInventory(), path);
            var bytes = await File.ReadAllBytesAsync(path);
            Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);
            Assert.Contains("totalFiles", Encoding.UTF8.GetString(bytes));
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
