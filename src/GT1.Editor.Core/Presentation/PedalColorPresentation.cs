using GT1.Editor.Core.Models;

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
/// Resolves the generic pedal color from explicit effect-catalog metadata and, where
/// required, the selected algorithm type. It never infers categories from asset filenames.
/// </summary>
public static class PedalColorResolver
{
    public static PedalColorPresentation Resolve(EffectDefinition effect, string? selectedType = null)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return Resolve(effect.CategoryKey, selectedType);
    }

    public static PedalColorPresentation Resolve(string? effectCategory, string? selectedType = null)
    {
        var key = Normalize(effectCategory);
        if (key == "drive-distortion")
            return ResolveDriveDistortionType(selectedType);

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

    private static PedalColorPresentation ResolveDriveDistortionType(string? selectedType)
    {
        var type = Normalize(selectedType).Replace(" ", string.Empty, StringComparison.Ordinal);
        if (type is "midboost" or "cleanbst" or "cleanboost" or "treblebst" or "trebleboost")
            return Create("booster", "Booster", "white", "#F5F5F5");

        if (type is "crunch" or "naturalod" or "warmod" or "bluesod"
            or "od-1" or "t-scream" or "turbood")
            return Create("overdrive", "Overdrive", "yellow", "#F2C230");

        if (type is "fatds" or "leadds" or "metalds" or "octfuzz" or "a-dist"
            or "distortion" or "rat" or "guvds" or "dst+" or "metalzone"
            or "60sfuzz" or "mufffuzz")
            return Create("distortion", "Distorção", "orange", "#E87524");

        return Create("other", "Tipo OD/DS não classificado", "black", "#202124", true);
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
