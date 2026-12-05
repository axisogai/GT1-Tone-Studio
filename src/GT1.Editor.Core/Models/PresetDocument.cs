namespace GT1.Editor.Core.Models;

/// <summary>In-memory patch document. Source bytes are retained and never mutated.</summary>
public sealed class PresetDocument
{
    private readonly byte[] _sourceBytes;

    public PresetDocument(
        string? name,
        ReadOnlySpan<byte> sourceBytes,
        IReadOnlyList<EffectBlock> blocks,
        IReadOnlyList<RawRecord> unparsedRecords,
        bool isComplete,
        IReadOnlyList<string> diagnostics)
    {
        Name = name;
        _sourceBytes = sourceBytes.ToArray();
        Blocks = blocks;
        UnparsedRecords = unparsedRecords;
        IsComplete = isComplete;
        Diagnostics = diagnostics;
    }

    public string? Name { get; }
    public ReadOnlyMemory<byte> SourceBytes => _sourceBytes;
    public IReadOnlyList<EffectBlock> Blocks { get; }
    public IReadOnlyList<RawRecord> UnparsedRecords { get; }
    public bool IsComplete { get; }
    public IReadOnlyList<string> Diagnostics { get; }
}
