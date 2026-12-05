using System.Text.Json;
using GT1.Editor.Presets.Inspection;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class BinaryComparisonReportFormatterTests
{
    private static BinaryComparisonReport CreateReport() =>
        PresetBinaryComparer.Compare(
            new byte[] { 0x10, 0x20, 0x30 },
            new byte[] { 0x10, 0x21, 0x30, 0x40 });

    [Fact]
    public void JsonContainsComparisonMetricsAndRanges()
    {
        var json = BinaryComparisonReportFormatter.ToJson(CreateReport());

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        Assert.Equal(3, root.GetProperty("leftLength").GetInt64());
        Assert.Equal(4, root.GetProperty("rightLength").GetInt64());
        Assert.Equal(2, root.GetProperty("commonPrefixLength").GetInt64());
        Assert.Equal(2, root.GetProperty("differentByteCount").GetInt64());
        Assert.Equal(2, root.GetProperty("differenceRanges").GetArrayLength());
    }

    [Fact]
    public void TextReportIncludesOffsetsAndRawDataDisclaimer()
    {
        var text = BinaryComparisonReportFormatter.ToText(CreateReport());

        Assert.Contains("Offset 0x00000001", text);
        Assert.Contains("Left : 20", text);
        Assert.Contains("Right: 21", text);
        Assert.Contains("not decoded GT-1 fields", text);
    }

    [Fact]
    public async Task ExportsJsonAndTextWithoutBom()
    {
        var report = CreateReport();
        var directory = Path.Combine(Path.GetTempPath(), $"gt1-report-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var jsonPath = Path.Combine(directory, "comparison.json");
        var textPath = Path.Combine(directory, "comparison.txt");

        try
        {
            await BinaryComparisonReportExportService.ExportJsonAsync(report, jsonPath);
            await BinaryComparisonReportExportService.ExportTextAsync(report, textPath);

            var jsonBytes = await File.ReadAllBytesAsync(jsonPath);
            var textBytes = await File.ReadAllBytesAsync(textPath);

            Assert.False(jsonBytes.Length >= 3 &&
                jsonBytes[0] == 0xEF && jsonBytes[1] == 0xBB && jsonBytes[2] == 0xBF);
            Assert.False(textBytes.Length >= 3 &&
                textBytes[0] == 0xEF && textBytes[1] == 0xBB && textBytes[2] == 0xBF);
            Assert.Contains("GT-1 RAW BINARY COMPARISON", await File.ReadAllTextAsync(textPath));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
