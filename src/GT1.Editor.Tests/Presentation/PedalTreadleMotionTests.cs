using GT1.Editor.Core.Presentation;
using Xunit;

namespace GT1.Editor.Tests.Presentation;

public sealed class PedalTreadleMotionTests
{
    [Theory]
    [InlineData(0, -15)]
    [InlineData(25, -7.5)]
    [InlineData(50, 0)]
    [InlineData(75, 7.5)]
    [InlineData(100, 15)]
    public void MapsPedalPositionToExpectedRotation(double position, double expected)
    {
        Assert.Equal(expected, PedalTreadleMotion.ToRotationDegrees(position), precision: 6);
    }

    [Theory]
    [InlineData(-20, -15)]
    [InlineData(120, 15)]
    public void ClampsPositionsToPhysicalTravel(double position, double expected)
    {
        Assert.Equal(expected, PedalTreadleMotion.ToRotationDegrees(position), precision: 6);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void RejectsNonFinitePedalPosition(double position)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PedalTreadleMotion.ToRotationDegrees(position));
    }
}
