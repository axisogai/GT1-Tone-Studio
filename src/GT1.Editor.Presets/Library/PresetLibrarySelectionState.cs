namespace GT1.Editor.Presets.Library;

/// <summary>
/// In-memory selection state for library rows. Selection is keyed by full path
/// and does not imply any operation on the selected preset files.
/// </summary>
public sealed class PresetLibrarySelectionState
{
    private readonly HashSet<string> _selectedPaths;

    public PresetLibrarySelectionState(IEnumerable<string>? initialPaths = null)
    {
        _selectedPaths = new HashSet<string>(PathComparer());
        if (initialPaths is not null)
        {
            foreach (var path in initialPaths)
            {
                AddValidated(path);
                _selectedPaths.Add(path);
            }
        }
    }

    public int Count => _selectedPaths.Count;

    public bool IsSelected(string fullPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullPath);
        return _selectedPaths.Contains(fullPath);
    }

    public bool Select(string fullPath)
    {
        AddValidated(fullPath);
        return _selectedPaths.Add(fullPath);
    }

    public bool Deselect(string fullPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullPath);
        return _selectedPaths.Remove(fullPath);
    }

    public bool Toggle(string fullPath)
    {
        AddValidated(fullPath);
        if (_selectedPaths.Remove(fullPath))
            return false;

        _selectedPaths.Add(fullPath);
        return true;
    }

    public int SelectMany(IEnumerable<string> fullPaths)
    {
        ArgumentNullException.ThrowIfNull(fullPaths);
        var added = 0;
        foreach (var path in fullPaths)
            if (Select(path))
                added++;
        return added;
    }

    public int SelectAll(IEnumerable<string> visiblePaths) => SelectMany(visiblePaths);

    public void Clear() => _selectedPaths.Clear();

    /// <summary>Returns an independent snapshot that callers cannot use to mutate this state.</summary>
    public IReadOnlySet<string> Snapshot() =>
        new HashSet<string>(_selectedPaths, PathComparer());

    private static void AddValidated(string fullPath) =>
        ArgumentException.ThrowIfNullOrWhiteSpace(fullPath);

    private static StringComparer PathComparer() =>
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
}