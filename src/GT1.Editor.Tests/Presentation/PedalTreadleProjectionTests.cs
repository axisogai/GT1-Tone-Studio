using GT1.Editor.Core.Presentation;
using Xunit;

namespace GT1.Editor.Tests.Presentation;

public sealed class PedalTreadleProjectionTests
{
    [Fact]
    public void UsesHorizontalWpfFieldOfViewAndPortraitViewportAspectRatio()
    {
        Assert.Equal(1.2426406871192852, PedalTreadleProjection.WorldHalfWidth, precision: 10);
        Assert.Equal(1.8639610306789278, PedalTreadleProjection.WorldHalfHeight, precision: 10);
        Assert.Equal(1.0873106012293746, PedalTreadleProjection.CanvasHalfWidth, precision: 10);
        Assert.Equal(1.6309659018440619, PedalTreadleProjection.CanvasHalfHeight, precision: 10);
    }

    [Theory]
    [InlineData(0, 1.6309659018440619)]
    [InlineData(0.5, 0)]
    [InlineData(1, -1.6309659018440619)]
    [InlineData(0.1, 1.3047727214752496)]
    public void MapsNormalizedCanvasYToPerspectivePlane(double normalizedY, double expected)
    {
        Assert.Equal(expected, PedalTreadleProjection.ToWorldY(normalizedY), precision: 10);
    }

    [Theory]
    [InlineData(-20, 0.05227454813602762)]
    [InlineData(0, 0)]
    [InlineData(20, -0.05227454813602762)]
    public void ConvertsSourcePixelOffsetToWorldSpace(double offsetPixels, double expected)
    {
        Assert.Equal(expected, PedalTreadleProjection.ToWorldOffsetY(offsetPixels), precision: 10);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void RejectsNonFiniteSourcePixelOffsets(double offsetPixels)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PedalTreadleProjection.ToWorldOffsetY(offsetPixels));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void RejectsInvalidNormalizedHingeCoordinates(double normalizedY)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PedalTreadleProjection.ToWorldY(normalizedY));
    }
}
