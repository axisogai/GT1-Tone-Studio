using GT1.Editor.Effects.Catalog;
using Xunit;

namespace GT1.Editor.Tests.Catalog;

public sealed class BossGt1EquivalenceCatalogLoaderTests
{
    private readonly BossGt1EquivalenceCatalogLoader _loader = new();

    [Fact]
    public void LoadsOwnerProvidedPedalToEffectMappingAndImageFilename()
    {
        const string json = """
        {
          "schemaVersion":"1.0.0",
          "title":"BOSS pedals to GT-1",
          "entries":[{
            "pedal":"OD-1",
            "gt1EffectName":"OD-1",
            "gt1Block":"OD/DS",
            "category":"overdrive",
            "description":"Classic overdrive",
            "associationType":"exactName",
            "visualAssetId":"real-boss-od1",
            "visualAssetStatus":"existing-real-equipment-asset-unreviewed",
            "visualAssetFileName":"boss-od1.png",
            "inboxCandidateFileName":"Boss OD-1 candidate.png"
          }],
          "integrationRules":["Reference only."]
        }
        """;

        var result = _loader.Load(json);

        Assert.Equal("1.0.0", result.SchemaVersion);
        var entry = Assert.Single(result.Entries);
        Assert.Equal("OD-1", entry.Pedal);
        Assert.Equal("OD-1", entry.Gt1EffectName);
        Assert.Equal("real-boss-od1", entry.VisualAssetId);
        Assert.Equal("boss-od1.png", entry.VisualAssetFileName);
        Assert.Equal("Boss OD-1 candidate.png", entry.InboxCandidateFileName);
        Assert.Contains("Reference only.", result.Warnings);
    }

    [Fact]
    public void RejectsImagePathTraversal()
    {
        const string json = """
        {"schemaVersion":"1.0.0","title":"BOSS","entries":[{
          "pedal":"OD-1","gt1EffectName":"OD-1","gt1Block":"OD/DS",
          "category":"overdrive","description":"Classic overdrive",
          "associationType":"exactName","visualAssetId":"x","visualAssetStatus":"pending",
          "visualAssetFileName":"../outside.png"
        }]}
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsInboxCandidatePathTraversal()
    {
        const string json = """
        {"schemaVersion":"1.0.0","title":"BOSS","entries":[{
          "pedal":"OD-1","gt1EffectName":"OD-1","gt1Block":"OD/DS",
          "category":"overdrive","description":"Classic overdrive",
          "associationType":"exactName","visualAssetId":null,"visualAssetStatus":"pending",
          "inboxCandidateFileName":"../outside.png"
        }]}
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsUnknownAssociationType()
    {
        const string json = """
        {
          "schemaVersion":"1.0.0",
          "title":"BOSS pedals to GT-1",
          "entries":[{
            "pedal":"OD-1","gt1EffectName":"OD-1","gt1Block":"OD/DS",
            "category":"overdrive","description":"Classic overdrive",
            "associationType":"guaranteed-circuit-emulation",
            "visualAssetId":null,"visualAssetStatus":"none"
          }]
        }
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsDuplicateMappings()
    {
        const string entry = """
        {"pedal":"OD-1","gt1EffectName":"OD-1","gt1Block":"OD/DS",
         "category":"overdrive","description":"Classic overdrive",
         "associationType":"exactName","visualAssetId":null,"visualAssetStatus":"none"}
        """;
        var json = $$"""
        {"schemaVersion":"1.0.0","title":"BOSS pedals to GT-1","entries":[{{entry}},{{entry}}]}
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }
}
