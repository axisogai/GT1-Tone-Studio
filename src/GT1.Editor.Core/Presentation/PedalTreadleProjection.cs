namespace GT1.Editor.Core.Presentation;

/// <summary>
/// Maps normalized image-canvas coordinates to the perspective plane used by
/// the layered pedal preview. Keep the constants synchronized with its WPF camera.
/// </summary>
public static class PedalTreadleProjection
{
    public const double CameraDistance = 3.0;
    public const double VerticalFieldOfViewDegrees = 45.0;
    public const double CanvasScale = 0.875;

    public static double WorldHalfHeight =>
        CameraDistance * Math.Tan(VerticalFieldOfViewDegrees * Math.PI / 360.0);

    /// <summary>Converts a normalized top-to-bottom canvas Y coordinate (0..1) to world Y.</summary>
    public static double ToWorldY(double normalizedY)
    {
        if (!double.IsFinite(normalizedY) || normalizedY < 0 || normalizedY > 1)
            throw new ArgumentOutOfRangeException(nameof(normalizedY),
                "Normalized hinge coordinate must be finite and within 0..1.");

        return (0.5 - normalizedY) * 2 * WorldHalfHeight * CanvasScale;
    }
}
