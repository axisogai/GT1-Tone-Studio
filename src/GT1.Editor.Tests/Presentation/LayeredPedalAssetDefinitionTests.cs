using GT1.Editor.Core.Presentation;
using Xunit;

namespace GT1.Editor.Tests.Presentation;

public sealed class LayeredPedalAssetDefinitionTests
{
    [Fact]
    public void AcceptsAlignedBaseAndTopLayersOnSharedCanvas()
    {
        var asset = new LayeredPedalAssetDefinition(
            "cry-baby",
            "pedals/wah/cry-baby-base.png",
            "pedals/wah/cry-baby-top.png",
            AspectRatio: 2d / 3d);

        Assert.Empty(LayeredPedalAssetDefinitionValidator.Validate(asset));
    }

    [Theory]
    [InlineData("../outside.png")]
    [InlineData("..\\outside.png")]
    [InlineData("C:\\assets\\pedal.png")]
    public void RejectsUnsafeLayerPaths(string path)
    {
        var asset = new LayeredPedalAssetDefinition(
            "wah", path, "pedals/wah/top.png", 2d / 3d);

        Assert.Contains(
            LayeredPedalAssetDefinitionValidator.Validate(asset),
            error => error.Contains("Base image path", StringComparison.Ordinal));
    }

    [Fact]
    public void RejectsInvalidCanvasAspectRatio()
    {
        var asset = new LayeredPedalAssetDefinition(
            "wah", "base.png", "top.png", double.NaN);

        Assert.Contains(
            LayeredPedalAssetDefinitionValidator.Validate(asset),
            error => error.Contains("aspect ratio", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4.1)]
    public void RejectsInvalidTopLayerScale(double scale)
    {
        var asset = new LayeredPedalAssetDefinition(
            "wah", "base.png", "top.png", 2d / 3d, TopScale: scale);

        Assert.Contains(
            LayeredPedalAssetDefinitionValidator.Validate(asset),
            error => error.Contains("Top layer scale", StringComparison.Ordinal));
    }

    [Fact]
    public void RejectsPivotOutsideSharedCanvas()
    {
        var asset = new LayeredPedalAssetDefinition(
            "wah", "base.png", "top.png", 2d / 3d, PivotX: 1.1);

        Assert.Contains(
            LayeredPedalAssetDefinitionValidator.Validate(asset),
            error => error.Contains("pivot", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void RejectsNonFiniteOffsetsAndRotation()
    {
        var asset = new LayeredPedalAssetDefinition(
            "wah", "base.png", "top.png", 2d / 3d,
            TopOffsetX: double.PositiveInfinity,
            TopRotationDegrees: double.NaN);

        var errors = LayeredPedalAssetDefinitionValidator.Validate(asset);

        Assert.Contains(errors, error => error.Contains("offsets", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(errors, error => error.Contains("rotation", StringComparison.OrdinalIgnoreCase));
    }
}
