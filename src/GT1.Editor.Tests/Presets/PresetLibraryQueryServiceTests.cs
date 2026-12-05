using GT1.Editor.Presets.Library;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class PresetLibraryQueryServiceTests
{
    private static PresetLibraryIndex CreateIndex() => new(
        1, @"C:\\Presets", "*.TSL", false, DateTimeOffset.UtcNow,
        [
            new(@"C:\\Presets\\Alpha.TSL", "Alpha.TSL", 100, 10, "AAAA"),
            new(@"C:\\Presets\\Beta.TSL", "Beta.TSL", 200, 20, "BBBB"),
            new(@"C:\\Presets\\Copy.TSL", "Copy.TSL", 100, 30, "AAAA"),
            new(@"C:\\Presets\\Notes.txt", "Notes.txt", 50, 40, "CCCC")
        ]);

    [Fact]
    public void SearchesNamesAndHashesWithoutCaseSensitivity()
    {
        var result = PresetLibraryQueryService.Query(
            CreateIndex(), new PresetLibraryQuery { SearchText = "alpha" });

        var item = Assert.Single(result.Items);
        Assert.Equal("Alpha.TSL", item.FileName);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public void FiltersExtensionLengthAndDuplicates()
    {
        var result = PresetLibraryQueryService.Query(CreateIndex(),
            new PresetLibraryQuery
            {
                Extension = "TSL",
                MinimumLength = 100,
                MaximumLength = 150,
                DuplicatesOnly = true
            });

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(new[] { "Alpha.TSL", "Copy.TSL" },
            result.Items.Select(item => item.FileName));
    }

    [Fact]
    public void SupportsSelectionSortingAndPaging()
    {
        var index = CreateIndex();
        var selected = new HashSet<string>(StringComparer.Ordinal)
        {
            @"C:\\Presets\\Alpha.TSL",
            @"C:\\Presets\\Beta.TSL",
            @"C:\\Presets\\Copy.TSL"
        };

        var result = PresetLibraryQueryService.Query(index,
            new PresetLibraryQuery
            {
                SortBy = PresetLibrarySortField.Length,
                Descending = true,
                Skip = 1,
                Take = 1
            }, selected);

        Assert.Equal(3, result.TotalCount);
        Assert.Equal("Alpha.TSL", Assert.Single(result.Items).FileName);
    }

    [Fact]
    public void RejectsInvalidRangesAndPaging()
    {
        Assert.Throws<ArgumentException>(() => PresetLibraryQueryService.Query(
            CreateIndex(), new PresetLibraryQuery { MinimumLength = 20, MaximumLength = 10 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => PresetLibraryQueryService.Query(
            CreateIndex(), new PresetLibraryQuery { Skip = -1 }));
    }
}
