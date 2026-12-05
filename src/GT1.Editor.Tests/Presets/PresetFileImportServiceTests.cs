using GT1.Editor.Presets.Parsing;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetFileImportServiceTests
{
    [Fact]
    public async Task ImportsLocalFileThroughParserWithoutChangingSource()
    {
        var path = Path.Combine(Path.GetTempPath(), $"gt1-import-{Guid.NewGuid():N}.bin");
        byte[] original = [0x47, 0x54, 0x31, 0x00, 0xFE, 0xFF];
        await File.WriteAllBytesAsync(path, original);

        try
        {
            var result = await PresetFileImportService.ImportFileAsync(
                path, new UnrecognizedPresetParser());

            Assert.Equal(original, result.Document.SourceBytes.ToArray());
            Assert.Equal(original, result.Document.UnparsedRecords[0].Bytes.ToArray());
            Assert.Equal(original, await File.ReadAllBytesAsync(path));
            Assert.False(result.Document.IsComplete);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task RejectsBlankPathAndNullParser()
    {
        var parser = new UnrecognizedPresetParser();

        await Assert.ThrowsAsync<ArgumentException>(
            () => PresetFileImportService.ImportFileAsync(" ", parser));
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => PresetFileImportService.ImportFileAsync("unused.bin", null!));
    }

    [Fact]
    public async Task PropagatesCancellationBeforeReading()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => PresetFileImportService.ImportFileAsync(
                "unused.bin", new UnrecognizedPresetParser(), cancellation.Token));
    }
}
