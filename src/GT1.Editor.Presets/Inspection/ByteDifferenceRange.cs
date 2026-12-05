namespace GT1.Editor.Presets.Inspection;

/// <summary>
/// A contiguous range that differs between two byte sequences.
/// Hex strings contain only the bytes present on each side; a shorter side may be empty.
/// </summary>
public sealed record ByteDifferenceRange(
    long Offset,
    int Length,
    string LeftHex,
    string RightHex);
