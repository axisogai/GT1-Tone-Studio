using GT1.Editor.Core.Presentation;
using Xunit;

namespace GT1.Editor.Tests.Presentation;

public sealed class PedalTreadleProjectionTests
{
    [Theory]
    [InlineData(0, 1.0873106012293746)]
    [InlineData(0.5, 0)]
    [InlineData(1, -1.0873106012293746)]
    [InlineData(0.1, 0.8698484809834997)]
    public void MapsNormalizedCanvasYToPerspectivePlane(double normalizedY, double expected)
    {
        Assert.Equal(expected, PedalTreadleProjection.ToWorldY(normalizedY), precision: 10);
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
