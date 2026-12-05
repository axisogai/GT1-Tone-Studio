namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Raw byte comparison results. Differences are descriptive only and have no format semantics.
/// </summary>
public sealed record BinaryComparisonReport(
    long LeftLength,
    long RightLength,
    string LeftSha256,
    string RightSha256,
    long CommonPrefixLength,
    long DifferentByteCount,
    IReadOnlyList<ByteDifferenceRange> DifferenceRanges)
{
    public bool AreIdentical =>
        LeftLength == RightLength && DifferentByteCount == 0;
}
