using GT1.Editor.Core.Models;
using GT1.Editor.Core.Presentation;
using Xunit;

namespace GT1.Editor.Tests.Presentation;

public sealed class PedalColorBlockResolverTests
{
    [Fact]
    public void Resolve_UsesExplicitPhaserCatalogEntryForFxBlock()
    {
        var block = new EffectBlock("FX1", "PHASER", true,
            new Dictionary<string, ParameterValue>(), []);
        var catalog = new[]
        {
            Definition("PHASER", "Phaser", ["FX1", "FX2"], "phaser"),
            Definition("FLANGER", "Flanger", ["FX1", "FX2"], "flanger")
        };

        var result = PedalColorBlockResolver.Resolve(block, catalog);

        Assert.Equal("green", result.ColorName);
        Assert.Equal("phaser", result.CategoryKey);
    }

    [Fact]
    public void Resolve_UsesOdDsBlockAndSelectedTubeScreamAlgorithm()
    {
        var block = new EffectBlock("OD_DS", "TUBE_SCREAM", true,
            new Dictionary<string, ParameterValue>(), []);
        var catalog = new[]
        {
            Definition("OD_DS", "OD/DS", ["OD_DS"], "drive-distortion")
        };

        var result = PedalColorBlockResolver.Resolve(block, catalog);

        Assert.Equal("yellow", result.ColorName);
        Assert.Equal("overdrive", result.CategoryKey);
    }

    [Fact]
    public void Resolve_UsesBlackWhenEffectCannotBeMatchedUnambiguously()
    {
        var block = new EffectBlock("FX1", "UNKNOWN_FX_999", true,
            new Dictionary<string, ParameterValue>(), []);
        var catalog = new[]
        {
            Definition("PHASER", "Phaser", ["FX1", "FX2"], "phaser"),
            Definition("FLANGER", "Flanger", ["FX1", "FX2"], "flanger")
        };

        var result = PedalColorBlockResolver.Resolve(block, catalog);

        Assert.Equal("black", result.ColorName);
        Assert.True(result.IsFallback);
    }

    private static EffectDefinition Definition(
        string id, string name, IReadOnlyList<string> blocks, string category) =>
        new(id, name, blocks, Array.Empty<ParameterDefinition>(),
            "partially-transcribed", category);
}
