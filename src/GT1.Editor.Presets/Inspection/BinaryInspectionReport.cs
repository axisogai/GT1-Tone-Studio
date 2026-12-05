namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// Describes raw file characteristics only. It assigns no meaning to offsets or byte values.
/// </summary>
public sealed record BinaryInspectionReport(
    long Length,
    string Sha256,
    string HexDump,
    int DistinctByteValues,
    int LongestRepeatedByteRun,
    long LongestRepeatedByteRunOffset,
    byte? LongestRepeatedByteValue,
    bool IsHexDumpTruncated);
