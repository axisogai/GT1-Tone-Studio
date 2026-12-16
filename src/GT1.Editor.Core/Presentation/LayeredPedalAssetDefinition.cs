namespace GT1.Editor.Core.Presentation;

/// <summary>
/// A two-layer pedal illustration. The base is rendered first and the movable top
/// is rendered above it. Both source images use one shared canvas and one shared scale.
/// </summary>
public sealed record LayeredPedalAssetDefinition(
    string Id,
    string BaseImage,
    string TopImage,
    double AspectRatio,
    double TopOffsetX = 0,
    double TopOffsetY = 0,
    double TopScale = 1,
    double TopRotationDegrees = 0,
    double PivotX = 0.5,
    double PivotY = 0.5);

public static class LayeredPedalAssetDefinitionValidator
{
    public static IReadOnlyList<string> Validate(LayeredPedalAssetDefinition? asset)
    {
        var errors = new List<string>();
        if (asset is null)
        {
            errors.Add("Layered pedal asset definition is required.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(asset.Id))
            errors.Add("Asset id is required.");

        ValidateRelativePath(asset.BaseImage, "Base image", errors);
        ValidateRelativePath(asset.TopImage, "Top image", errors);

        if (!double.IsFinite(asset.AspectRatio) || asset.AspectRatio <= 0)
            errors.Add("Canvas aspect ratio must be a finite positive number.");

        if (!double.IsFinite(asset.TopOffsetX) || !double.IsFinite(asset.TopOffsetY))
            errors.Add("Top layer offsets must be finite numbers.");

        if (!double.IsFinite(asset.TopScale) || asset.TopScale <= 0 || asset.TopScale > 4)
            errors.Add("Top layer scale must be greater than 0 and at most 4.");

        if (!double.IsFinite(asset.TopRotationDegrees))
            errors.Add("Top layer rotation must be finite.");

        if (!double.IsFinite(asset.PivotX) || asset.PivotX < 0 || asset.PivotX > 1
            || !double.IsFinite(asset.PivotY) || asset.PivotY < 0 || asset.PivotY > 1)
            errors.Add("Top layer pivot coordinates must be normalized values between 0 and 1.");

        return errors;
    }

    private static void ValidateRelativePath(string? path, string label, ICollection<string> errors)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            errors.Add($"{label} path is required.");
            return;
        }

        var normalized = path.Replace('\\', '/');
        var isWindowsRooted = normalized.Length >= 3
            && char.IsLetter(normalized[0])
            && normalized[1] == ':'
            && normalized[2] == '/';
        var isUncRooted = normalized.StartsWith("//", StringComparison.Ordinal);

        if (Path.IsPathRooted(path) || isWindowsRooted || isUncRooted
            || normalized.Split('/').Any(segment => segment == ".."))
            errors.Add($"{label} path must be relative and cannot traverse parent directories.");
    }
}
