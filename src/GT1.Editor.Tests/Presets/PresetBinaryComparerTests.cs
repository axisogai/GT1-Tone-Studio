using GT1.Editor.Presets.Inspection;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetBinaryComparerTests
{
    [Fact]
    public void ReportsIdenticalFiles()
    {
        byte[] bytes = [0x01, 0x02, 0x03];

        var report = PresetBinaryComparer.Compare(bytes, bytes);

        Assert.True(report.AreIdentical);
        Assert.Equal(3, report.CommonPrefixLength);
        Assert.Equal(0, report.DifferentByteCount);
        Assert.Empty(report.DifferenceRanges);
        Assert.Equal(report.LeftSha256, report.RightSha256);
    }

    [Fact]
    public void GroupsAdjacentDifferencesIntoRanges()
    {
        byte[] left = [0x10, 0x20, 0x30, 0x40, 0x50, 0x60];
        byte[] right = [0x10, 0x21, 0x31, 0x40, 0x51, 0x60];

        var report = PresetBinaryComparer.Compare(left, right);

        Assert.Equal(1, report.CommonPrefixLength);
        Assert.Equal(3, report.DifferentByteCount);
        Assert.Equal(2, report.DifferenceRanges.Count);
        Assert.Equal(1, report.DifferenceRanges[0].Offset);
        Assert.Equal(2, report.DifferenceRanges[0].Length);
        Assert.Equal("2020", report.DifferenceRanges[0].LeftHex);
        Assert.Equal("2121", report.DifferenceRanges[0].RightHex);
        Assert.Equal(4, report.DifferenceRanges[1].Offset);
    }

    [Fact]
    public void ReportsExtraBytesAtEndOfLongerFile()
    {
        byte[] left = [0xAA, 0xBB];
        byte[] right = [0xAA, 0xBB, 0xCC, 0xDD];

        var report = PresetBinaryComparer.Compare(left, right);

        Assert.False(report.AreIdentical);
        Assert.Equal(2, report.CommonPrefixLength);
        Assert.Equal(2, report.DifferentByteCount);
        Assert.Single(report.DifferenceRanges);
        Assert.Equal(2, report.DifferenceRanges[0].Offset);
        Assert.Equal(2, report.DifferenceRanges[0].Length);
        Assert.Empty(report.DifferenceRanges[0].LeftHex);
        Assert.Equal("CCDD", report.DifferenceRanges[0].RightHex);
    }

    [Fact]
    public void HandlesEmptyInputs()
    {
        var report = PresetBinaryComparer.Compare(
            ReadOnlyMemory<byte>.Empty,
            ReadOnlyMemory<byte>.Empty);

        Assert.True(report.AreIdentical);
        Assert.Equal(0, report.CommonPrefixLength);
        Assert.Empty(report.DifferenceRanges);
    }
}
