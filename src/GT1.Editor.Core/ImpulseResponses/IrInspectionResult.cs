namespace GT1.Editor.Core.ImpulseResponses;

public sealed record IrInspectionResult(
    bool IsSupported,
    string? ErrorCode,
    string? ErrorMessage,
    IrAudioFormat? Format,
    long DataBytes,
    double? PeakEstimate,
    IReadOnlyList<string> Warnings)
{
    public static IrInspectionResult Unsupported(string code, string message) =>
        new(false, code, message, null, 0, null, Array.Empty<string>());
}
