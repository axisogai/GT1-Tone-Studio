using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GT1.Editor.Core.Models;
using GT1.Editor.Effects.Catalog;

namespace GT1.Editor.App.ViewModels;

public sealed class BossGt1EquivalenceViewModel : ObservableObject
{
    private readonly IReadOnlyList<BossGt1EquivalenceItemViewModel> _allEntries;
    private string _searchText = string.Empty;
    private BossGt1EquivalenceItemViewModel? _selectedEntry;
    private string _statusMessage;

    public BossGt1EquivalenceViewModel()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "data", "catalog", "boss-gt1-equivalences.v1.json");
        try
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Arquivo de equivalências não encontrado.", path);

            var catalog = new BossGt1EquivalenceCatalogLoader().Load(File.ReadAllText(path));
            Title = catalog.Title;
            _allEntries = catalog.Entries.Select(x => new BossGt1EquivalenceItemViewModel(x)).ToArray();
            _statusMessage = $"{_allEntries.Count} associações carregadas. Referência de consulta; não representa edição de parâmetros ou prova de modelagem circuital.";
            foreach (var warning in catalog.Warnings)
                Warnings.Add(warning);
        }
        catch (Exception ex)
        {
            Title = "Pedais BOSS ↔ efeitos GT-1";
            _allEntries = Array.Empty<BossGt1EquivalenceItemViewModel>();
            _statusMessage = $"Catálogo de equivalências indisponível: {ex.Message}";
        }

        ApplyFilter();
        SelectedEntry = Entries.FirstOrDefault();
    }

    public string Title { get; }
    public ObservableCollection<BossGt1EquivalenceItemViewModel> Entries { get; } = [];
    public ObservableCollection<string> Warnings { get; } = [];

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

    public BossGt1EquivalenceItemViewModel? SelectedEntry
    {
        get => _selectedEntry;
        set => SetProperty(ref _selectedEntry, value);
    }

    private void ApplyFilter()
    {
        var query = SearchText.Trim();
        var selected = SelectedEntry;
        var matches = string.IsNullOrEmpty(query)
            ? _allEntries
            : _allEntries.Where(x =>
                x.Pedal.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Gt1EffectName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Gt1Block.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Category.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Description.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();

        Entries.Clear();
        foreach (var item in matches)
            Entries.Add(item);

        SelectedEntry = selected is not null && Entries.Contains(selected)
            ? selected
            : Entries.FirstOrDefault();
    }
}

public sealed class BossGt1EquivalenceItemViewModel
{
    public BossGt1EquivalenceItemViewModel(BossGt1Equivalence item)
    {
        Pedal = item.Pedal;
        Gt1EffectName = item.Gt1EffectName;
        Gt1Block = item.Gt1Block;
        Category = item.Category;
        Description = item.Description;
        AssociationType = item.AssociationType switch
        {
            "exactName" => "Nome coincidente",
            "userReference" => "Referência fornecida",
            "functional" => "Correspondência funcional",
            _ => item.AssociationType
        };
        VisualAssetId = item.VisualAssetId ?? "—";
        VisualAssetStatus = item.VisualAssetStatus switch
        {
            "approved-illustrative" => "Aprovado para uso ilustrativo",
            "no-approved-specific-asset" => "Sem imagem específica aprovada",
            _ => item.VisualAssetStatus
        };
        VisualAssetImage = LoadVisualAssetImage(item.VisualAssetFileName);
        VisualAssetFileName = item.VisualAssetFileName ?? "—";
        InboxCandidateFileName = item.InboxCandidateFileName ?? "—";
    }

    public string Pedal { get; }
    public string Gt1EffectName { get; }
    public string Gt1Block { get; }
    public string Category { get; }
    public string Description { get; }
    public string AssociationType { get; }
    public string VisualAssetId { get; }
    public string VisualAssetStatus { get; }
    public string VisualAssetFileName { get; }
    public string InboxCandidateFileName { get; }
    public ImageSource? VisualAssetImage { get; }

    private static ImageSource? LoadVisualAssetImage(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName is "." or ".." ||
            fileName.Contains('/') ||
            fileName.IndexOf((char)92) >= 0 ||
            !string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal))
            return null;

        var path = Path.Combine(AppContext.BaseDirectory, "data", "assets", "pedals", "boss", fileName);
        if (!File.Exists(path))
            return null;

        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or NotSupportedException or FormatException or ArgumentException)
        {
            return null;
        }
    }
}
