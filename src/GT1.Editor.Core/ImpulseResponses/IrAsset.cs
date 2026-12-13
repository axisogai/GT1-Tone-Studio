namespace GT1.Editor.Core.ImpulseResponses;

/// <summary>Non-destructive library metadata for an impulse-response source file.</summary>
public sealed record IrAsset(
    string Id,
    string DisplayName,
    string SourcePath,
    string Sha256,
    IrAudioFormat Format,
    string Origin,
    bool IsFavorite = false,
    string? Cabinet = null,
    string? Speaker = null,
    string? Microphone = null,
    string? MicrophonePosition = null);
