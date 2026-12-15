namespace GT1.Editor.Core.Presentation;

/// <summary>Image-relative geometry for a read-only pedal skin. Coordinates are normalized to the complete source image (0..1).</summary>
public sealed record PedalSkinDefinition(string Id, string Image, double AspectRatio,
    IReadOnlyList<PedalSkinKnob> Knobs, IReadOnlyList<PedalSkinLed> Leds);

/// <summary>ParameterId stays null until a mapping is supported by reliable evidence.</summary>
public sealed record PedalSkinKnob(string Id, double CenterX, double CenterY, double Radius,
    string? ParameterId = null, double ZeroAngleDegrees = -135);

/// <summary>Visual LED anchor; not an assertion about live hardware state.</summary>
public sealed record PedalSkinLed(string Id, double CenterX, double CenterY, double Radius, string? Color = null);

public static class PedalSkinDefinitionValidator
{
    public static IReadOnlyList<string> Validate(PedalSkinDefinition? skin)
    {
        var errors = new List<string>();
        if (skin is null) { errors.Add("Skin definition is required."); return errors; }
        if (string.IsNullOrWhiteSpace(skin.Id)) errors.Add("Skin id is required.");
        if (string.IsNullOrWhiteSpace(skin.Image)) errors.Add("Skin image path is required.");
        else if (Path.IsPathRooted(skin.Image) || skin.Image.Replace('\\', '/').Split('/').Any(segment => segment == ".."))
            errors.Add("Skin image path must be relative and cannot traverse parent directories.");
        if (!double.IsFinite(skin.AspectRatio) || skin.AspectRatio <= 0)
            errors.Add("Aspect ratio must be a finite positive number.");

        ValidateIds(skin.Knobs.Select(item => item.Id), "knob", errors);
        ValidateIds(skin.Leds.Select(item => item.Id), "LED", errors);
        foreach (var knob in skin.Knobs)
        {
            ValidatePoint(knob.CenterX, knob.CenterY, $"Knob '{knob.Id}'", errors);
            if (!double.IsFinite(knob.Radius) || knob.Radius <= 0 || knob.Radius > 0.5)
                errors.Add($"Knob '{knob.Id}' radius must be greater than 0 and at most 0.5.");
            if (!double.IsFinite(knob.ZeroAngleDegrees)) errors.Add($"Knob '{knob.Id}' zero angle must be finite.");
            if (string.IsNullOrWhiteSpace(knob.Id)) errors.Add("Knob id is required.");
        }
        foreach (var led in skin.Leds)
        {
            ValidatePoint(led.CenterX, led.CenterY, $"LED '{led.Id}'", errors);
            if (!double.IsFinite(led.Radius) || led.Radius <= 0 || led.Radius > 0.25)
                errors.Add($"LED '{led.Id}' radius must be greater than 0 and at most 0.25.");
            if (string.IsNullOrWhiteSpace(led.Id)) errors.Add("LED id is required.");
        }
        return errors;
    }

    private static void ValidatePoint(double x, double y, string label, ICollection<string> errors)
    {
        if (!double.IsFinite(x) || x < 0 || x > 1 || !double.IsFinite(y) || y < 0 || y > 1)
            errors.Add($"{label} center coordinates must be normalized values between 0 and 1.");
    }

    private static void ValidateIds(IEnumerable<string> ids, string kind, ICollection<string> errors)
    {
        var values = ids.Where(id => !string.IsNullOrWhiteSpace(id)).ToArray();
        if (values.Distinct(StringComparer.OrdinalIgnoreCase).Count() != values.Length)
            errors.Add($"{kind} ids must be unique (case-insensitive).");
    }
}
