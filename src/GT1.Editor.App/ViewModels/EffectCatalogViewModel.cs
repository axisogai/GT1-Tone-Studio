using System.Collections.ObjectModel;
using System.IO;
using GT1.Editor.Effects.Catalog;
using GT1.Editor.Core.Models;

namespace GT1.Editor.App.ViewModels;

public sealed class EffectCatalogViewModel : ObservableObject
{
    private readonly List<EffectCatalogEffectViewModel> _allEffects = [];
    private EffectCatalogEffectViewModel? _selectedEffect;
    private string _searchText = string.Empty;
    private string _catalogTitle = "Catálogo GT-1";
    private string _catalogStatus = "Não carregado";
    private string _catalogSummary = "O catálogo ainda não foi carregado.";
    private string _statusMessage = string.Empty;

    public EffectCatalogViewModel()
    {
        LoadCatalog();
    }

    public ObservableCollection<EffectCatalogEffectViewModel> Effects { get; } = [];
    public ObservableCollection<EffectCatalogParameterViewModel> Parameters { get; } = [];
    public ObservableCollection<string> Warnings { get; } = [];

    public string CatalogTitle
    {
        get => _catalogTitle;
        private set => SetProperty(ref _catalogTitle, value);
    }

    public string CatalogStatus
    {
        get => _catalogStatus;
        private set => SetProperty(ref _catalogStatus, value);
    }

    public string CatalogSummary
    {
        get => _catalogSummary;
        private set => SetProperty(ref _catalogSummary, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public EffectCatalogEffectViewModel? SelectedEffect
    {
        get => _selectedEffect;
        set
        {
            if (SetProperty(ref _selectedEffect, value))
                LoadParameters();
        }
    }

    public int EffectCount => _allEffects.Count;
    public int ParameterCount => _allEffects.Sum(effect => effect.ParameterCount);
    public int TslBindingCount => _allEffects.Sum(effect => effect.Parameters.Sum(parameter => parameter.TslKeys?.Count ?? 0));

    private void LoadCatalog()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "data", "catalog", "gt1-catalog.v0.1.json");
            if (!File.Exists(path))
            {
                StatusMessage = $"Arquivo do catálogo não encontrado: {path}";
                CatalogStatus = "Indisponível";
                return;
            }

            var result = new EffectCatalogLoader().Load(File.ReadAllText(path));
            CatalogTitle = $"{result.Manufacturer} {result.Model}";
            CatalogStatus = result.Status;
            _allEffects.Clear();
            _allEffects.AddRange(result.Effects.Select(effect => new EffectCatalogEffectViewModel(effect)));

            Warnings.Clear();
            foreach (var warning in result.Warnings)
                Warnings.Add(warning);

            CatalogSummary = $"{EffectCount} famílias/entradas · {ParameterCount} parâmetros · " +
                $"{TslBindingCount} vínculos de chaves TSL · {Warnings.Count} avisos de evidência";
            StatusMessage = "Catálogo carregado em modo somente leitura. Opções e vínculos sem evidência completa não são tratados como valores editáveis.";

            ApplyFilter();
            SelectedEffect = Effects.FirstOrDefault();
            OnPropertyChanged(nameof(EffectCount));
            OnPropertyChanged(nameof(ParameterCount));
            OnPropertyChanged(nameof(TslBindingCount));
        }
        catch (Exception exception)
        {
            CatalogStatus = "Falha no catálogo";
            StatusMessage = $"Não foi possível carregar o catálogo: {exception.GetType().Name}: {exception.Message}";
        }
    }

    private void ApplyFilter()
    {
        var query = SearchText.Trim();
        var selectedId = SelectedEffect?.Id;
        var matches = string.IsNullOrEmpty(query)
            ? _allEffects
            : _allEffects.Where(effect =>
                effect.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                effect.SupportedBlocksLabel.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                effect.EvidenceStatus.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        Effects.Clear();
        foreach (var effect in matches)
            Effects.Add(effect);

        if (selectedId is not null)
            SelectedEffect = Effects.FirstOrDefault(effect => effect.Id == selectedId);
        if (SelectedEffect is null && Effects.Count > 0)
            SelectedEffect = Effects[0];
        if (Effects.Count == 0)
            Parameters.Clear();
    }

    private void LoadParameters()
    {
        Parameters.Clear();
        if (SelectedEffect is null)
            return;

        foreach (var parameter in SelectedEffect.Parameters)
            Parameters.Add(new EffectCatalogParameterViewModel(parameter));
    }
}

public sealed class EffectCatalogEffectViewModel
{
    public EffectCatalogEffectViewModel(EffectDefinition definition)
    {
        Id = definition.Id;
        DisplayName = definition.DisplayName;
        SupportedBlocksLabel = string.Join(", ", definition.SupportedBlocks);
        EvidenceStatus = definition.EvidenceStatus;
        Parameters = definition.Parameters;
    }

    public string Id { get; }
    public string DisplayName { get; }
    public string SupportedBlocksLabel { get; }
    public string EvidenceStatus { get; }
    public IReadOnlyList<ParameterDefinition> Parameters { get; }
    public int ParameterCount => Parameters.Count;
}

public sealed class EffectCatalogParameterViewModel
{
    public EffectCatalogParameterViewModel(ParameterDefinition parameter)
    {
        DisplayName = parameter.DisplayName;
        DataTypeLabel = parameter.DataType.ToString();
        RangeLabel = parameter.Minimum is null && parameter.Maximum is null
            ? "Não definida"
            : $"{parameter.Minimum?.ToString() ?? "—"} a {parameter.Maximum?.ToString() ?? "—"}";
        Unit = parameter.Unit ?? string.Empty;
        AllowedValuesLabel = parameter.AllowedValues is { Count: > 0 }
            ? string.Join(", ", parameter.AllowedValues)
            : "—";
        AvailabilityCondition = parameter.AvailabilityCondition ?? "—";
        EvidenceStatus = parameter.EvidenceStatus;
        SourceLabel = parameter.SourcePage is int page ? $"Parameter Guide · p. {page}" : "Sem página";
        TslKeysLabel = parameter.TslKeys is { Count: > 0 }
            ? string.Join(", ", parameter.TslKeys)
            : "Não mapeada";
        TslKeyEncoding = parameter.TslKeyEncoding ?? "—";
        EnumSource = parameter.EnumSource ?? "—";
        SyncMode = parameter.SyncMode ?? "—";
    }

    public string DisplayName { get; }
    public string DataTypeLabel { get; }
    public string RangeLabel { get; }
    public string Unit { get; }
    public string AllowedValuesLabel { get; }
    public string AvailabilityCondition { get; }
    public string EvidenceStatus { get; }
    public string SourceLabel { get; }
    public string TslKeysLabel { get; }
    public string TslKeyEncoding { get; }
    public string EnumSource { get; }
    public string SyncMode { get; }
}
