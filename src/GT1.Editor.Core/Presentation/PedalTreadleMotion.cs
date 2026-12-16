namespace GT1.Editor.Core.Presentation;

/// <summary>
/// Maps the GT-1 Pedal FX position range (0..100) to a restrained treadle
/// rotation around the top layer's hinge pivot.
/// </summary>
public static class PedalTreadleMotion
{
    public const double MinimumPosition = 0;
    public const double MaximumPosition = 100;
    public const double MinimumRotationDegrees = -15;
    public const double MaximumRotationDegrees = 15;

    public static double ToRotationDegrees(double pedalPosition)
    {
        if (!double.IsFinite(pedalPosition))
            throw new ArgumentOutOfRangeException(nameof(pedalPosition), "Pedal position must be finite.");

        var normalized = (Math.Clamp(pedalPosition, MinimumPosition, MaximumPosition) - MinimumPosition)
            / (MaximumPosition - MinimumPosition);

        return MinimumRotationDegrees
            + normalized * (MaximumRotationDegrees - MinimumRotationDegrees);
    }
}
