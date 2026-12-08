using GT1.Editor.Core.Models;
using GT1.Editor.Core.Presentation;
using Xunit;

namespace GT1.Editor.Tests.Presentation;

public sealed class PedalColorResolverTests
{
    [Theory]
    [InlineData("phaser", "green", "#36A852")]
    [InlineData("PHASER", "green", "#36A852")]
    [InlineData("flanger", "purple", "#8054C7")]
    [InlineData("overdrive", "yellow", "#F2C230")]
    [InlineData("distortion", "orange", "#E87524")]
    [InlineData("distorção", "orange", "#E87524")]
    [InlineData("delay", "pink", "#E879B9")]
    [InlineData("booster", "white", "#F5F5F5")]
    [InlineData("modulation", "blue", "#2878D0")]
    [InlineData("modulação", "blue", "#2878D0")]
    public void Resolve_UsesApprovedCategoryColor(string category, string colorName, string hex)
    {
        var result = PedalColorResolver.Resolve(category);

        Assert.Equal(colorName, result.ColorName);
        Assert.Equal(hex, result.Hex);
        Assert.False(result.IsFallback);
    }

    [Fact]
    public void Resolve_PrioritizesPhaserAndFlangerOverBroadModulationCategory()
    {
        Assert.Equal("green", PedalColorResolver.Resolve("phaser").ColorName);
        Assert.Equal("purple", PedalColorResolver.Resolve("flanger").ColorName);
        Assert.Equal("blue", PedalColorResolver.Resolve("modulation").ColorName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("unknown-effect-family")]
    [InlineData("compressor")]
    public void Resolve_UsesBlackFallbackForMissingOrUnclassifiedCategories(string? category)
    {
        var result = PedalColorResolver.Resolve(category);

        Assert.Equal("other", result.CategoryKey);
        Assert.Equal("black", result.ColorName);
        Assert.Equal("#202124", result.Hex);
        Assert.True(result.IsFallback);
    }

    [Fact]
    public void Resolve_DoesNotExposeMutableDomainState()
    {
        var result = PedalColorResolver.Resolve("delay");

        Assert.Equal("delay", result.CategoryKey);
        Assert.Equal("Delay", result.Label);
    }

    [Theory]
    [InlineData("MID BOOST", "white")]
    [InlineData("CLEAN BST", "white")]
    [InlineData("CLEAN BOOST", "white")]
    [InlineData("TREBLE BST", "white")]
    [InlineData("TREBLE BOOST", "white")]
    [InlineData("NATURAL OD", "yellow")]
    [InlineData("T-SCREAM", "yellow")]
    [InlineData("CRUNCH", "yellow")]
    [InlineData("FAT DS", "orange")]
    [InlineData("METAL ZONE", "orange")]
    [InlineData("60S FUZZ", "orange")]
    public void Resolve_DriveDistortionUsesSelectedAlgorithmType(string selectedType, string expectedColor)
    {
        var result = PedalColorResolver.Resolve("drive-distortion", selectedType);

        Assert.Equal(expectedColor, result.ColorName);
        Assert.False(result.IsFallback);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("unmapped OD/DS algorithm")]
    public void Resolve_UnknownDriveDistortionTypeUsesBlackFallback(string? selectedType)
    {
        var result = PedalColorResolver.Resolve("drive-distortion", selectedType);

        Assert.Equal("black", result.ColorName);
        Assert.True(result.IsFallback);
    }
    [Fact]
    public void Resolve_ConsumesCatalogEffectCategoryMetadata()
    {
        var definition = new EffectDefinition(
            "PHASER", "PHASER", new[] { "FX1", "FX2" },
            Array.Empty<ParameterDefinition>(), "partially-transcribed", "phaser");

        var result = PedalColorResolver.Resolve(definition);

        Assert.Equal("green", result.ColorName);
        Assert.Equal("phaser", result.CategoryKey);
    }
}
