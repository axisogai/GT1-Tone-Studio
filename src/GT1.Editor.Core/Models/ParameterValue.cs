namespace GT1.Editor.Core.Models;

/// <summary>A typed view over a parameter value while retaining its original bytes.</summary>
public sealed class ParameterValue
{
    private readonly byte[] _originalBytes;

    public ParameterValue(string parameterId, string valueKind, object? value, ReadOnlySpan<byte> originalBytes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(parameterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(valueKind);
        ParameterId = parameterId;
        ValueKind = valueKind;
        Value = value;
        _originalBytes = originalBytes.ToArray();
    }

    public string ParameterId { get; }
    public string ValueKind { get; }
    public object? Value { get; }
    public ReadOnlyMemory<byte> OriginalBytes => _originalBytes;
    public bool IsModified { get; private set; }

    public ParameterValue WithValue(object? value)
    {
        var copy = new ParameterValue(ParameterId, ValueKind, value, _originalBytes);
        copy.IsModified = true;
        return copy;
    }
}
