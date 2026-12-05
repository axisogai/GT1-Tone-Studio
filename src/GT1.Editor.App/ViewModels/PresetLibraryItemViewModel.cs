using GT1.Editor.Presets.Library;

namespace GT1.Editor.App.ViewModels;

public sealed class PresetLibraryItemViewModel : ObservableObject
{
    private readonly Action<PresetLibraryItemViewModel, bool> _selectionChanged;
    private bool _isSelected;

    public PresetLibraryItemViewModel(
        PresetLibraryItemPresentation item,
        Action<PresetLibraryItemViewModel, bool> selectionChanged)
    {
        Item = item;
        _selectionChanged = selectionChanged;
        _isSelected = item.IsSelected;
    }

    public PresetLibraryItemPresentation Item { get; }
    public string FullPath => Item.FullPath;
    public string FileName => Item.FileName;
    public string RelativeFolder => Item.RelativeFolder;
    public string SizeLabel => Item.SizeLabel;
    public DateTimeOffset LastModifiedUtc => Item.LastModifiedUtc;
    public string Sha256 => Item.Sha256;
    public string DuplicateLabel => Item.IsDuplicate ? $"Sim ({Item.DuplicateCount})" : "—";

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (!SetProperty(ref _isSelected, value))
                return;
            _selectionChanged(this, value);
        }
    }
}

public sealed record PresetLibraryGroupViewModel(
    string Folder,
    IReadOnlyList<PresetLibraryItemViewModel> Items)
{
    public string Header => $"{Folder} ({Items.Count})";
}
