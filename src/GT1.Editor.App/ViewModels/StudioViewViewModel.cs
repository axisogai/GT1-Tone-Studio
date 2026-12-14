using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GT1.Editor.Core.Models;
using GT1.Editor.Core.Presentation;
using GT1.Editor.Effects.Catalog;
using GT1.Editor.Presets.Parsing;

namespace GT1.Editor.App.ViewModels;

/// <summary>
/// Read-only visual projection of the effect summaries exposed by the TSL parser.
/// It does not reinterpret source bytes or write anything back to a preset.
/// </summary>
public sealed class StudioViewViewModel : ObservableObject
{
    private readonly IReadOnlyList<EffectDefinition> _catalog;
    private StudioPatchItemViewModel? _selectedPatch;
    private StudioBlockItemViewModel? _selectedBlock;
    private string _statusMessage = "Importe um LiveSet GT-1 para visualizar os módulos reconhecidos.";

    public StudioViewViewModel()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "data", "catalog", "gt1-catalog.v0.1.json");
        if (File.Exists(path))
        {
            try
            {
                _catalog = new EffectCatalogLoader().Load(File.ReadAllText(path)).Effects;
            }
            catch (Exception exception)
            {
                _catalog = Array.Empty<EffectDefinition>();
                _statusMessage = $"Catálogo visual indisponível: {exception.Message}";
            }
        }
        else
        {
            _catalog = Array.Empty<EffectDefinition>();
            _statusMessage = $"Catálogo visual não encontrado: {path}";
        }
    }

    public ObservableCollection<StudioPatchItemViewModel> Patches { get; } = [];
    public ObservableCollection<StudioBlockItemViewModel> Blocks { get; } = [];

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public StudioPatchItemViewModel? SelectedPatch
    {
        get => _selectedPatch;
        set
        {
            if (SetProperty(ref _selectedPatch, value))
                LoadSelectedPatch();
        }
    }

    public StudioBlockItemViewModel? SelectedBlock
    {
        get => _selectedBlock;
        set => SetProperty(ref _selectedBlock, value);
    }

    public void Load(Gt1TslMetadata? metadata)
    {
        Patches.Clear();
        Blocks.Clear();
        SelectedPatch = null;
        SelectedBlock = null;

        if (metadata is null)
        {
            StatusMessage = "O arquivo importado não contém metadados de LiveSet GT-1 reconhecidos.";
            return;
        }

        foreach (var patch in metadata.Patches)
            Patches.Add(new StudioPatchItemViewModel(patch));

        SelectedPatch = Patches.FirstOrDefault();
        StatusMessage = Patches.Count == 0
            ? "Nenhum patch foi encontrado no LiveSet."
            : $"{Patches.Count:N0} patch(es) disponíveis. Visualização somente leitura; parâmetros semânticos ainda não foram decodificados.";
    }

    private void LoadSelectedPatch()
    {
        Blocks.Clear();
        SelectedBlock = null;
        if (SelectedPatch is null)
            return;

        foreach (var effect in SelectedPatch.Effects)
            Blocks.Add(CreateBlock(effect));

        SelectedBlock = Blocks.FirstOrDefault();
    }

    private StudioBlockItemViewModel CreateBlock(Gt1TslEffectSummary effect)
    {
        PedalColorPresentation color;
        var isAmplifier = effect.Module.StartsWith("Preamp", StringComparison.OrdinalIgnoreCase);

        if (isAmplifier)
        {
            color = new PedalColorPresentation("amplifier", "Amplificador", "graphite", "#3A4654", false);
        }
        else if (string.Equals(effect.Module, "OD/DS", StringComparison.OrdinalIgnoreCase))
        {
            color = PedalColorResolver.Resolve("drive-distortion", effect.EffectName);
        }
        else if (string.Equals(effect.Module, "Delay", StringComparison.OrdinalIgnoreCase))
        {
            color = PedalColorResolver.Resolve("delay");
        }
        else if (string.Equals(effect.Module, "Chorus", StringComparison.OrdinalIgnoreCase))
        {
            color = PedalColorResolver.Resolve("modulation");
        }
        else
        {
            var definition = _catalog.FirstOrDefault(item =>
                string.Equals(item.DisplayName, effect.EffectName, StringComparison.OrdinalIgnoreCase)
                || string.Equals(item.Id, NormalizeId(effect.EffectName), StringComparison.OrdinalIgnoreCase));

            color = definition is null
                ? PedalColorResolver.Resolve((string?)null)
                : PedalColorResolver.Resolve(definition);
        }

        return new StudioBlockItemViewModel(effect, color, isAmplifier, LoadPedalImage(color, isAmplifier, effect.Module, effect.EffectName));
    }

    private static ImageSource? LoadPedalImage(PedalColorPresentation color, bool isAmplifier, string module, string effectName)
    {
        if (isAmplifier)
            return null;

        var relativePath =
            string.Equals(module, "OD/DS", StringComparison.OrdinalIgnoreCase)
                && string.Equals(effectName, "Treble Boost", StringComparison.OrdinalIgnoreCase)
                ? Path.Combine("boosters", "rangemaster.png")
            : module is "FX1" or "FX2"
                && string.Equals(effectName, "Chorus", StringComparison.OrdinalIgnoreCase)
                ? Path.Combine("boss", "boss-ch1.png")
            : string.Equals(effectName, "ROTARY", StringComparison.OrdinalIgnoreCase)
                ? Path.Combine("rotary", "leslie-145.png")
                : string.Equals(effectName, "SUB DELAY", StringComparison.OrdinalIgnoreCase)
                    || UsesGenericBossGt100Fallback(module, effectName)
                    ? Path.Combine("processors", "boss-gt100.png")
            : color.CategoryKey switch
        {
            "modulation" => Path.Combine("colored", "boss blue.png"),
            "overdrive" => Path.Combine("colored", "boss yellow.png"),
            "distortion" => Path.Combine("colored", "boss orange.png"),
            "phaser" => Path.Combine("neutral", "BackgroundEraser_20261207_073945313.png"),
            "delay" => Path.Combine("colored", "boss pink.png"),
            "flanger" => Path.Combine("colored", "boss purple.png"),
            "booster" => Path.Combine("neutral", "BackgroundEraser_20261207_073512031.png"),
            _ => Path.Combine("colored", "boss black.png")
        };

        var path = Path.Combine(AppContext.BaseDirectory, "data", "assets", "pedals", relativePath);
        if (!File.Exists(path))
            return null;

        var image = new BitmapImage();
        image.BeginInit();
        image.UriSource = new Uri(path, UriKind.Absolute);
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.EndInit();
        image.Freeze();
        return image;
    }

    internal static bool UsesGenericBossGt100Fallback(string module, string effectName)
    {
        var normalizedModule = new string(module
            .Where(char.IsLetterOrDigit)
            .Select(char.ToUpperInvariant)
            .ToArray());
        var normalizedEffect = new string(effectName
            .Where(char.IsLetterOrDigit)
            .Select(char.ToUpperInvariant)
            .ToArray());

        // Keep the approved illustration list constrained to its declared GT-1 blocks.
        // The dedicated Compressor block still needs verified type IDs before its
        // numeric TSL values can be translated into these display names.
        if (normalizedModule == "COMPRESSOR")
        {
            return normalizedEffect is
                "HIBAND" or "HIGHBAND" or
                "LIGHT" or "FAT" or
                "MILD" or "MILDN" or "STEREO";
        }

        if (normalizedModule is "FX1" or "FX2")
        {
            return normalizedEffect is
                "TONEMODIFY" or
                "GUITARSIM" or
                "AGUITARSIM" or "ACGTRSIM" or
                "ACOUSTICSIM" or "ACOUSTICGUITARSIM";
        }

        return false;
    }

    private static string NormalizeId(string value) =>
        new string(value.Trim().ToUpperInvariant()
            .Select(character => char.IsLetterOrDigit(character) ? character : '_').ToArray()).Trim('_');
}

public sealed class StudioPatchItemViewModel
{
    public StudioPatchItemViewModel(Gt1TslPatchSummary patch)
    {
        Name = patch.Name;
        PatchNumber = patch.PatchNumber ?? "—";
        Effects = patch.ActiveEffects;
        DisplayLabel = string.IsNullOrWhiteSpace(patch.PatchNumber)
            ? patch.Name
            : $"{patch.PatchNumber} · {patch.Name}";
    }

    public string Name { get; }
    public string PatchNumber { get; }
    public string DisplayLabel { get; }
    public IReadOnlyList<Gt1TslEffectSummary> Effects { get; }
}

public sealed class StudioBlockItemViewModel
{
    public StudioBlockItemViewModel(
        Gt1TslEffectSummary effect,
        PedalColorPresentation color,
        bool isAmplifier,
        ImageSource? pedalImage)
    {
        Module = effect.Module;
        EffectName = effect.EffectName;
        ActivationState = effect.ActivationState;
        ColorName = color.Label;
        ColorHex = color.Hex;
        CategoryKey = color.CategoryKey;
        IsFallback = color.IsFallback;
        IsAmplifier = isAmplifier;
        PedalImage = pedalImage;
    }

    public ImageSource? PedalImage { get; }
    public string Module { get; }
    public string EffectName { get; }
    public string ActivationState { get; }
    public string ColorName { get; }
    public string ColorHex { get; }
    public string CategoryKey { get; }
    public bool IsFallback { get; }
    public bool IsAmplifier { get; }
    /// <summary>True for wah and GT-1 functions operated by an expression pedal.</summary>
    public bool IsExpressionPedal =>
        !IsAmplifier
        && (Module.Contains("PEDAL FX", StringComparison.OrdinalIgnoreCase)
            || Module.Contains("FOOT VOL", StringComparison.OrdinalIgnoreCase)
            || EffectName.Contains("WAH", StringComparison.OrdinalIgnoreCase)
            || EffectName.Contains("PEDAL BND", StringComparison.OrdinalIgnoreCase));
    /// <summary>True only for the Tape algorithm in the DELAY block; its knobs are illustrative.</summary>
    public bool IsTapeDelay =>
        string.Equals(Module, "Delay", StringComparison.OrdinalIgnoreCase)
        && (EffectName.Contains("TAPE", StringComparison.OrdinalIgnoreCase)
            || EffectName.Contains("TAPE DELAY", StringComparison.OrdinalIgnoreCase));
    /// <summary>True for the dedicated SUB DELAY visual, rendered as a wide floor processor.</summary>
    public bool IsSubDelay =>
        string.Equals(EffectName, "SUB DELAY", StringComparison.OrdinalIgnoreCase);
    /// <summary>True whenever this block displays the shared wide GT-100 processor illustration.</summary>
    public bool IsGt100Illustration =>
        IsSubDelay || StudioViewViewModel.UsesGenericBossGt100Fallback(Module, EffectName);
    public string DisplayTitle => $"{Module} · {EffectName}";
}
