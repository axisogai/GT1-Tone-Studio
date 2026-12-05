using GT1.Editor.Presets.Parsing;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class UnrecognizedPresetParserTests
{
    private readonly UnrecognizedPresetParser _parser = new();

    [Fact]
    public void Parse_PreservesEveryInputByteAsOpaqueRecord()
    {
        byte[] input = [0x00, 0x01, 0x10, 0x7F, 0x80, 0xFE, 0xFF];

        var result = _parser.Parse(input);

        Assert.False(result.Document.IsComplete);
        Assert.Empty(result.Document.Blocks);
        Assert.Single(result.Document.UnparsedRecords);
        Assert.Equal(input, result.Document.SourceBytes.ToArray());
        Assert.Equal(input, result.Document.UnparsedRecords[0].Bytes.ToArray());
        Assert.Equal(0, result.Document.UnparsedRecords[0].Offset);
        Assert.Contains("sem interpretação", result.Document.UnparsedRecords[0].Diagnostic);
        Assert.NotEmpty(result.Warnings);
    }

    [Fact]
    public void Parse_EmptyInputDoesNotInventRecordsOrBlocks()
    {
        var result = _parser.Parse(ReadOnlyMemory<byte>.Empty);

        Assert.False(result.Document.IsComplete);
        Assert.Empty(result.Document.Blocks);
        Assert.Empty(result.Document.UnparsedRecords);
        Assert.Empty(result.Document.SourceBytes.ToArray());
        Assert.NotEmpty(result.Document.Diagnostics);
    }

    [Fact]
    public void Parse_DoesNotModifyCallerBuffer()
    {
        byte[] input = [1, 2, 3, 4];

        var result = _parser.Parse(input);
        input[0] = 99;

        Assert.Equal(new byte[] { 1, 2, 3, 4 }, result.Document.SourceBytes.ToArray());
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, result.Document.UnparsedRecords[0].Bytes.ToArray());
    }
}
