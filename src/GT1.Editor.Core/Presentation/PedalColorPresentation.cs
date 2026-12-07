namespace GT1.Editor.Core.Presentation;

/// <summary>
/// Presentation-only pedal identity. It must never be written back to preset/domain data.
/// </summary>
public sealed record PedalColorPresentation(
    string CategoryKey,
    string Label,
    string ColorName,
    string Hex,
    bool IsFallback);

/// <summary>
/// Resolves the generic pedal color from an already-classified GT-1 effect category.
/// This resolver deliberately does not infer categories from effect names or image assets.
/// </summary>
public static class PedalColorResolver
{
    public static PedalColorPresentation Resolve(string? effectCategory)
    {
        var key = Normalize(effectCategory);
        return key switch
        {
            "phaser" => Create("phaser", "Phaser", "green", "#36A852"),
            "flanger" => Create("flanger", "Flanger", "purple", "#8054C7"),
            "overdrive" => Create("overdrive", "Overdrive", "yellow", "#F2C230"),
            "distortion" or "distorcao" => Create("distortion", "Distorção", "orange", "#E87524"),
            "delay" => Create("delay", "Delay", "pink", "#E879B9"),
            "booster" or "boost" => Create("booster", "Booster", "white", "#F5F5F5"),
            "modulation" or "modulacao" => Create("modulation", "Modulações", "blue", "#2878D0"),
            _ => Create("other", "Outros / não classificado", "black", "#202124", true)
        };
    }

    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        return value.Trim().ToLowerInvariant()
            .Replace("ç", "c", StringComparison.Ordinal)
            .Replace("ã", "a", StringComparison.Ordinal);
    }

    private static PedalColorPresentation Create(
        string key, string label, string colorName, string hex, bool fallback = false) =>
        new(key, label, colorName, hex, fallback);
}
