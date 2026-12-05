using GT1.Editor.Core.Models;

namespace GT1.Editor.Presets.Serialization;

/// <summary>Local-file serialization only. This contract does not imply device upload support.</summary>
public interface IPresetSerializer
{
    PresetSerializationResult Serialize(PresetDocument document);
}

public sealed record PresetSerializationResult(
    ReadOnlyMemory<byte> Bytes,
    bool IsByteExact,
    IReadOnlyList<string> Warnings);
