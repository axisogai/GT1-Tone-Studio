using GT1.Editor.Core.Models;

namespace GT1.Editor.Presets.Parsing;

/// <summary>
/// Fail-closed parser used until a GT-1 record layout is supported by verified fixtures.
/// It preserves the complete input as opaque data and deliberately exposes no effect blocks.
/// </summary>
public sealed class UnrecognizedPresetParser : IPresetParser
{
    public const string Version = "0.1.0-opaque";

    public PresetParseResult Parse(ReadOnlyMemory<byte> source)
    {
        var diagnostics = new List<string>
        {
            "Formato GT-1 ainda não decodificado por um parser validado; conteúdo mantido integralmente como registro opaco."
        };

        IReadOnlyList<RawRecord> rawRecords = source.IsEmpty
            ? Array.Empty<RawRecord>()
            : new[]
            {
                new RawRecord(
                    index: 0,
                    offset: 0,
                    bytes: source.Span,
                    diagnostic: "Arquivo inteiro preservado sem interpretação.")
            };

        var document = new PresetDocument(
            name: null,
            sourceBytes: source.Span,
            blocks: Array.Empty<EffectBlock>(),
            unparsedRecords: rawRecords,
            isComplete: false,
            diagnostics: diagnostics);

        return new PresetParseResult(
            document,
            Version,
            diagnostics);
    }
}
