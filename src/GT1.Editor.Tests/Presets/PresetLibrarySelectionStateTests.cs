using GT1.Editor.Presets.Library;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetLibrarySelectionStateTests
{
    [Fact]
    public void SelectDeselectAndToggleTrackResultingState()
    {
        var state = new PresetLibrarySelectionState();

        Assert.True(state.Select(@"C:\Presets\A.TSL"));
        Assert.False(state.Select(@"C:\Presets\A.TSL"));
        Assert.True(state.IsSelected(@"C:\Presets\A.TSL"));
        Assert.False(state.Toggle(@"C:\Presets\A.TSL"));
        Assert.False(state.IsSelected(@"C:\Presets\A.TSL"));
        Assert.True(state.Toggle(@"C:\Presets\A.TSL"));
        Assert.True(state.Deselect(@"C:\Presets\A.TSL"));
        Assert.False(state.Deselect(@"C:\Presets\A.TSL"));
        Assert.Equal(0, state.Count);
    }

    [Fact]
    public void SelectAllAddsOnlyMissingVisiblePathsAndSnapshotIsIndependent()
    {
        var state = new PresetLibrarySelectionState([@"C:\Presets\A.TSL"]);

        var added = state.SelectAll([
            @"C:\Presets\A.TSL",
            @"C:\Presets\B.TSL",
            @"C:\Presets\C.TSL"
        ]);

        Assert.Equal(2, added);
        var snapshot = state.Snapshot();
        Assert.Equal(3, snapshot.Count);

        state.Clear();

        Assert.Equal(0, state.Count);
        Assert.Equal(3, snapshot.Count);
    }

    [Fact]
    public void RejectsBlankPaths()
    {
        var state = new PresetLibrarySelectionState();
        Assert.Throws<ArgumentException>(() => state.Select(" "));
        Assert.Throws<ArgumentException>(() => state.IsSelected(""));
    }
}
