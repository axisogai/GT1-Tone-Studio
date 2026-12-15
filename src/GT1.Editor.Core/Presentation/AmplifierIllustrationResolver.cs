namespace GT1.Editor.Core.Presentation;

/// <summary>Resolves explicitly approved amplifier illustrations without guessing from model names.</summary>
public static class AmplifierIllustrationResolver
{
    public static string? ResolveFileName(string? amplifierName)
    {
        if (string.IsNullOrWhiteSpace(amplifierName))
            return null;

        var normalized = new string(amplifierName
            .Where(char.IsLetterOrDigit)
            .Select(char.ToUpperInvariant)
            .ToArray());

        return normalized is "STACKCRUNCH" or "HIGAINSTACK"
            ? "boss-stack-4x2.png"
            : null;
    }
}
