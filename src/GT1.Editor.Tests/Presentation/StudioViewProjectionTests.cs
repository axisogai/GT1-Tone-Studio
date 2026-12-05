using GT1.Editor.Core.Models;
using GT1.Editor.Core.Presentation;
using Xunit;

namespace GT1.Editor.Tests.Presentation;

public sealed class StudioViewProjectionTests
{
    [Fact]
    public void Build_ProjectsBlocksInOriginalOrder()
    {
        var document = CreateDocument(
            new EffectBlock("OD_DS", "TUBE_SCREAM", true,
                new Dictionary<string, ParameterValue>(), []),
            new EffectBlock("PREAMP", null, null,
                new Dictionary<string, ParameterValue>(), []));

        var result = StudioViewProjection.Build(document);

        Assert.Equal(new[] { "OD_DS", "PREAMP" }, result.Select(x => x.BlockId));
        Assert.Equal(new[] { 1, 2 }, result.Select(x => x.Position));
    }

    [Fact]
    public void Build_UsesRawIdentifiersInsteadOfInventingFriendlyNames()
    {
        var document = CreateDocument(
            new EffectBlock("FX1", "UNKNOWN_MODEL_17", true,
                new Dictionary<string, ParameterValue>(), []));

        var result = Assert.Single(StudioViewProjection.Build(document));

        Assert.Equal("FX1", result.DisplayName);
        Assert.Equal("UNKNOWN_MODEL_17", result.EffectLabel);
    }

    [Fact]
    public void Build_ReportsUnknownEffectAndEnabledStateExplicitly()
    {
        var document = CreateDocument(
            new EffectBlock("FX2", null, null,
                new Dictionary<string, ParameterValue>(), []));

        var result = Assert.Single(StudioViewProjection.Build(document));

        Assert.Equal("Tipo não identificado", result.EffectLabel);
        Assert.Equal("Não informado", result.EnabledLabel);
        Assert.Null(result.Enabled);
    }

    [Fact]
    public void Build_SelectionMatchesOnlyTheRequestedBlockId()
    {
        var document = CreateDocument(
            new EffectBlock("FX1", "CHORUS", true,
                new Dictionary<string, ParameterValue>(), []),
            new EffectBlock("DELAY", "DIGITAL", false,
                new Dictionary<string, ParameterValue>(), []));

        var result = StudioViewProjection.Build(document, "DELAY");

        Assert.False(result[0].IsSelected);
        Assert.True(result[1].IsSelected);
        Assert.Equal("OFF", result[1].EnabledLabel);
    }

    [Fact]
    public void Build_DoesNotChangeSourceBytesOrDomainBlocks()
    {
        byte[] source = [1, 2, 3, 4];
        var block = new EffectBlock("REVERB", "HALL", true,
            new Dictionary<string, ParameterValue>(), []);
        var document = CreateDocument(source, block);

        _ = StudioViewProjection.Build(document, "REVERB");

        Assert.Equal(source, document.SourceBytes.ToArray());
        Assert.Same(block, document.Blocks[0]);
    }

    private static PresetDocument CreateDocument(params EffectBlock[] blocks) =>
        CreateDocument([10, 20, 30], blocks);

    private static PresetDocument CreateDocument(byte[] bytes, params EffectBlock[] blocks) =>
        new("Projection fixture", bytes, blocks, [], true, []);
}
