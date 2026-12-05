using GT1.Editor.Presets.Inspection;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetBinaryInspectorTests
{
    [Fact]
    public void ReportsLengthHashAndRawHexWithoutInterpretingBytes()
    {
        byte[] source = [0x41, 0x42, 0x00, 0xFF];

        var report = PresetBinaryInspector.Inspect(source);

        Assert.Equal(4, report.Length);
        Assert.Equal("7051E29EE147CBD5A87D1A247C761F575A9AC52368FC510CFE57BF66937FF1D", report.Sha256);
        Assert.Contains("00000000", report.HexDump);
        Assert.Contains("41 42 00 FF", report.HexDump);
        Assert.Equal(4, report.DistinctByteValues);
        Assert.False(report.IsHexDumpTruncated);
    }

    [Fact]
    public void FindsLongestAdjacentRepeatedByteRun()
    {
        byte[] source = [0x10, 0x20, 0x20, 0x20, 0x30];

        var report = PresetBinaryInspector.Inspect(source);

        Assert.Equal(3, report.LongestRepeatedByteRun);
        Assert.Equal(1, report.LongestRepeatedByteRunOffset);
        Assert.Equal((byte)0x20, report.LongestRepeatedByteValue);
    }

    [Fact]
    public void LimitsHexDumpAndReportsOmittedByteCount()
    {
        byte[] source = [0x41, 0x42, 0x43, 0x44, 0x45];

        var report = PresetBinaryInspector.Inspect(source, maxDumpBytes: 3);

        Assert.True(report.IsHexDumpTruncated);
        Assert.Contains("3 byte(s) omitted", report.HexDump);
        Assert.DoesNotContain("44 45", report.HexDump);
    }

    [Fact]
    public void HandlesEmptyInput()
    {
        var report = PresetBinaryInspector.Inspect(ReadOnlyMemory<byte>.Empty);

        Assert.Equal(0, report.Length);
        Assert.Equal(0, report.DistinctByteValues);
        Assert.Equal(0, report.LongestRepeatedByteRun);
        Assert.Equal(-1, report.LongestRepeatedByteRunOffset);
        Assert.Null(report.LongestRepeatedByteValue);
        Assert.Empty(report.HexDump);
    }

    [Theory]
    [InlineData(-1, 16)]
    [InlineData(10, 0)]
    [InlineData(10, 65)]
    public void RejectsInvalidOptions(int maxDumpBytes, int bytesPerLine)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PresetBinaryInspector.Inspect(new ReadOnlyMemory<byte>(new byte[] { 0x01 }), maxDumpBytes, bytesPerLine));
    }
}
