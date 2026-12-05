using GT1.Editor.Presets.Library;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetLibraryPresentationServiceTests
{
    private static PresetLibraryIndex CreateIndex()
    {
        var root = Path.Combine(Path.GetTempPath(), "GT1-Presets");
        return new PresetLibraryIndex(
            1, root, "*.TSL", true, DateTimeOffset.UtcNow,
            [
                Entry(root, "Lead.TSL", 1024, "AAAA"),
                Entry(root, "Copy.TSL", 1024, "AAAA"),
                Entry(Path.Combine(root, "Bank A"), "Clean.TSL", 2048, "BBBB"),
                Entry(Path.Combine(root, "Bank B"), "Crunch.TSL", 4096, "CCCC")
            ]);
    }

    private static PresetLibraryIndexEntry Entry(string folder, string name, long length, string hash)
    {
        var path = Path.Combine(folder, name);
        return new PresetLibraryIndexEntry(
            path, name, length, DateTime.UtcNow.Ticks, hash);
    }

    [Fact]
    public void BuildsRowsWithFolderAndDuplicateMetadata()
    {
        var result = PresetLibraryPresentationService.Build(CreateIndex());

        Assert.Equal(4, result.Items.Count);
        Assert.Equal(3, result.Groups.Count);

        var lead = result.Items.Single(item => item.FileName == "Lead.TSL");
        Assert.Equal(".", lead.RelativeFolder);
        Assert.True(lead.IsDuplicate);
        Assert.Equal(2, lead.DuplicateCount);
        Assert.Equal("1 KB", lead.SizeLabel);

        var clean = result.Items.Single(item => item.FileName == "Clean.TSL");
        Assert.Equal("Bank A", clean.RelativeFolder);
        Assert.False(clean.IsDuplicate);
        Assert.Equal(0, clean.DuplicateCount);
    }

    [Fact]
    public void AppliesQueryAndSelectionToPresentationRows()
    {
        var index = CreateIndex();
        var selectedPath = index.Files.Single(item => item.FileName == "Clean.TSL").FullPath;
        var selected = new HashSet<string>(StringComparer.Ordinal) { selectedPath };

        var result = PresetLibraryPresentationService.Build(
            index,
            new PresetLibraryQuery { Extension = ".TSL", DuplicatesOnly = false },
            selected,
            groupByFolder: false);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.Items.Count);
        Assert.Equal("Clean.TSL", Assert.Single(result.Items).FileName);
        Assert.True(result.Items[0].IsSelected);
        Assert.Empty(result.Groups);
        Assert.False(result.IsGroupedByFolder);
    }
}
