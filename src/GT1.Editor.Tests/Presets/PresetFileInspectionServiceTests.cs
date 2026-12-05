using GT1.Editor.Presets.Inspection;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetFileInspectionServiceTests
{
    [Fact]
    public async Task InspectsLocalFileWithoutChangingItsContents()
    {
        var path = Path.Combine(Path.GetTempPath(), $"gt1-inspector-{Guid.NewGuid():N}.bin");
        byte[] original = [0x47, 0x54, 0x31, 0x00, 0xFF];
        await File.WriteAllBytesAsync(path, original);

        try
        {
            var report = await PresetFileInspectionService.InspectFileAsync(path);
            var after = await File.ReadAllBytesAsync(path);

            Assert.Equal(original.Length, report.Length);
            Assert.Equal(original, after);
            Assert.Equal("47543100FF", Convert.ToHexString(after));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task RejectsBlankPath()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => PresetFileInspectionService.InspectFileAsync(" "));
    }

    [Fact]
    public async Task PropagatesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var path = Path.Combine(Path.GetTempPath(), $"gt1-inspector-{Guid.NewGuid():N}.bin");
        await File.WriteAllBytesAsync(path, [0x01]);

        try
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => PresetFileInspectionService.InspectFileAsync(
                    path, cancellationToken: cancellation.Token));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
