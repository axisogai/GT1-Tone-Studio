namespace GT1.Editor.Core.Models;

/// <summary>Opaque source record preserved when its meaning is not yet understood.</summary>
public sealed class RawRecord
{
    private readonly byte[] _bytes;

    public RawRecord(int index, int offset, ReadOnlySpan<byte> bytes, string? diagnostic = null)
    {
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        Index = index;
        Offset = offset;
        _bytes = bytes.ToArray();
        Diagnostic = diagnostic;
    }

    public int Index { get; }
    public int Offset { get; }
    public ReadOnlyMemory<byte> Bytes => _bytes;
    public string? Diagnostic { get; }
}
