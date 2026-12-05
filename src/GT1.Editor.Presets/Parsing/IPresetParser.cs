using GT1.Editor.Core.Models;

namespace GT1.Editor.Presets.Parsing;

/// <summary>
/// Parser boundary. Implementations must retain unrecognized records and report incomplete parses.
/// No hardware communication belongs in this assembly.
/// </summary>
public interface IPresetParser
{
    PresetParseResult Parse(ReadOnlyMemory<byte> source);
}

public sealed record PresetParseResult(
    PresetDocument Document,
    string ParserVersion,
    IReadOnlyList<string> Warnings,
    Gt1TslMetadata? TslMetadata = null);
