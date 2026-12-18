namespace GT1.Editor.Core.Presentation;

/// <summary>
/// Maps normalized image-canvas coordinates to the perspective plane used by
/// the layered pedal preview. WPF PerspectiveCamera.FieldOfView is horizontal,
/// so the vertical frustum extent must be derived from the viewport aspect ratio.
/// </summary>
public static class PedalTreadleProjection
{
    public const double CameraDistance = 3.0;
    public const double HorizontalFieldOfViewDegrees = 45.0;
    public const double ViewportWidth = 320.0;
    public const double ViewportHeight = 480.0;
    public const double SourceCanvasHeight = 1248.0;
    public const double ViewportAspectRatio = ViewportWidth / ViewportHeight;
    public const double CanvasScale = 0.875;

    public static double WorldHalfWidth =>
        CameraDistance * Math.Tan(HorizontalFieldOfViewDegrees * Math.PI / 360.0);

    public static double WorldHalfHeight => WorldHalfWidth / ViewportAspectRatio;

    public static double CanvasHalfWidth => WorldHalfWidth * CanvasScale;
    public static double CanvasHalfHeight => WorldHalfHeight * CanvasScale;

    /// <summary>Converts a vertical pixel offset in the source canvas to world-space Y.</summary>
    public static double ToWorldOffsetY(double offsetPixels)
    {
        if (!double.IsFinite(offsetPixels))
            throw new ArgumentOutOfRangeException(nameof(offsetPixels), "Pixel offset must be finite.");

        // Source-image Y grows downward, while world-space Y grows upward.
        return -offsetPixels / SourceCanvasHeight * 2 * CanvasHalfHeight;
    }

    /// <summary>Converts a normalized top-to-bottom canvas Y coordinate (0..1) to world Y.</summary>
    public static double ToWorldY(double normalizedY)
    {
        if (!double.IsFinite(normalizedY) || normalizedY < 0 || normalizedY > 1)
            throw new ArgumentOutOfRangeException(nameof(normalizedY),
                "Normalized hinge coordinate must be finite and within 0..1.");

        return (0.5 - normalizedY) * 2 * CanvasHalfHeight;
    }
}
