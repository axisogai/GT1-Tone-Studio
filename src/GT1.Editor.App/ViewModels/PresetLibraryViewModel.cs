using System.Collections.ObjectModel;
using System.IO;
using GT1.Editor.Presets.Library;

namespace GT1.Editor.App.ViewModels;

public sealed class PresetLibraryViewModel : ObservableObject
{
    private readonly PresetLibrarySelectionState _selection = new();
    private PresetLibraryIndex? _index;
    private string _directoryPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    private string _searchText = string.Empty;
    private bool _duplicatesOnly;
    private bool _isBusy;
    private string _statusMessage = "Informe a pasta dos presets e clique em Indexar pasta.";

    public PresetLibraryViewModel()
    {
        VisualAudit = new VisualAssetAuditViewModel();
        EffectCatalog = new EffectCatalogViewModel();
        BossGt1Equivalences = new BossGt1EquivalenceViewModel();
        PresetImport = new PresetImportViewModel();
        PresetCompare = new PresetCompareViewModel();
        PedalLayerPreview = new PedalLayerPreviewViewModel();
        RefreshCommand = new AsyncRelayCommand(RefreshAsync, () => !IsBusy);
        SelectVisibleCommand = new RelayCommand(SelectVisible);
        ClearSelectionCommand = new RelayCommand(ClearSelection);
    }

    public VisualAssetAuditViewModel VisualAudit { get; }
    public EffectCatalogViewModel EffectCatalog { get; }
    public BossGt1EquivalenceViewModel BossGt1Equivalences { get; }
    public PresetImportViewModel PresetImport { get; }
    public PresetCompareViewModel PresetCompare { get; }
    public PedalLayerPreviewViewModel PedalLayerPreview { get; }

    public ObservableCollection<PresetLibraryItemViewModel> Items { get; } = [];
    public ObservableCollection<PresetLibraryGroupViewModel> Groups { get; } = [];

    public AsyncRelayCommand RefreshCommand { get; }
    public RelayCommand SelectVisibleCommand { get; }
    public RelayCommand ClearSelectionCommand { get; }

    public string DirectoryPath
    {
        get => _directoryPath;
        set => SetProperty(ref _directoryPath, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyQuery();
        }
    }

    public bool DuplicatesOnly
    {
        get => _duplicatesOnly;
        set
        {
            if (SetProperty(ref _duplicatesOnly, value))
                ApplyQuery();
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                RefreshCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(CanInteract));
            }
        }
    }

    public bool CanInteract => !IsBusy;
    public int SelectedCount => _selection.Count;

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    private async Task RefreshAsync()
    {
        if (string.IsNullOrWhiteSpace(DirectoryPath))
        {
            StatusMessage = "Informe um caminho de pasta válido.";
            return;
        }

        IsBusy = true;
        StatusMessage = "Indexando arquivos em modo somente leitura...";
        try
        {
            var indexPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "GT1-Tone-Studio", "Library", "preset-library-index.json");

            var result = await PresetLibraryIndexService.RefreshAsync(
                DirectoryPath, indexPath, "*.TSL", recursive: true);

            _index = result.Index;
            _selection.Clear();
            ApplyQuery();
            var presentationStatus = StatusMessage;

            if (result.Index.Files.Count == 0)
            {
                StatusMessage = $"Nenhum arquivo .TSL foi encontrado em: {Path.GetFullPath(DirectoryPath)}. " +
                    "Use 'Escolher pasta...' para apontar para a pasta que contém os presets.";
            }
            else
            {
                StatusMessage = $"Indexação: {result.Index.Files.Count} arquivo(s); " +
                    $"lista: {Items.Count} item(ns); grupos: {Groups.Count}. " +
                    $"{result.HashedFileCount} hash(s) calculado(s), {result.ReusedHashCount} reutilizado(s), " +
                    $"{result.Inventory.DuplicateGroups.Count} grupo(s) duplicado(s). " +
                    $"Detalhe da apresentação: {presentationStatus}";
            }
            OnPropertyChanged(nameof(SelectedCount));
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            StatusMessage = $"Não foi possível indexar a pasta: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyQuery()
    {
        if (_index is null)
            return;

        try
        {
            var query = new PresetLibraryQuery
            {
                SearchText = SearchText,
                DuplicatesOnly = DuplicatesOnly ? true : null,
                SortBy = PresetLibrarySortField.Name
            };

            // selectedPaths in the presentation service is a FILTER, not merely
            // a selection marker. Passing the current selection here made the
            // initial empty selection hide every preset from the library.
            var presentation = PresetLibraryPresentationService.Build(
                _index, query, selectedPaths: null, groupByFolder: true);

            Items.Clear();
            foreach (var item in presentation.Items)
            {
                var row = item with { IsSelected = _selection.IsSelected(item.FullPath) };
                Items.Add(new PresetLibraryItemViewModel(row, OnItemSelectionChanged));
            }

            Groups.Clear();
            foreach (var group in presentation.Groups)
            {
                var groupItems = group.Items
                    .Select(item => Items.First(row => PathComparer().Equals(row.FullPath, item.FullPath)))
                    .ToArray();
                Groups.Add(new PresetLibraryGroupViewModel(group.Folder, groupItems));
            }

            StatusMessage = $"{presentation.TotalCount} preset(s) encontrado(s).";
        }
        catch (Exception exception)
        {
            // Keep presentation failures visible instead of leaving a successful
            // indexing message that can be mistaken for a populated library.
            StatusMessage = $"Falha ao montar a lista ({exception.GetType().Name}): {exception.Message}";
        }
    }

    private void OnItemSelectionChanged(PresetLibraryItemViewModel item, bool isSelected)
    {
        if (isSelected)
            _selection.Select(item.FullPath);
        else
            _selection.Deselect(item.FullPath);

        OnPropertyChanged(nameof(SelectedCount));
    }

    private void SelectVisible()
    {
        _selection.SelectAll(Items.Select(item => item.FullPath));
        foreach (var item in Items)
            item.IsSelected = true;
        OnPropertyChanged(nameof(SelectedCount));
    }

    private void ClearSelection()
    {
        _selection.Clear();
        foreach (var item in Items)
            item.IsSelected = false;
        OnPropertyChanged(nameof(SelectedCount));
    }

    private static StringComparer PathComparer() =>
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
}
