using Xunit;
using GT1.Editor.Effects.Catalog;

namespace GT1.Editor.Tests.Catalog;

public sealed class EffectCatalogLoaderTests
{
    private readonly EffectCatalogLoader _loader = new();

    private static string FixturePath => Path.Combine(
        AppContext.BaseDirectory, "Fixtures", "gt1-catalog.v0.1.json");

    [Fact]
    public void LoadsCurrentCatalogAndRetainsPartialStatus()
    {
        var result = _loader.Load(File.ReadAllText(FixturePath));

        Assert.Equal("0.1.0", result.SchemaVersion);
        Assert.Equal("BOSS / Roland", result.Manufacturer);
        Assert.Equal("GT-1", result.Model);
        Assert.Equal("partial", result.Status);
        Assert.Equal(11, result.BlockFamilies.Count);
        Assert.Equal(24, result.Effects.Count);
        Assert.Contains(result.Warnings, warning => warning.Contains("not production-complete", StringComparison.Ordinal));
        Assert.Contains(result.Effects, effect => effect.DisplayName == "PREAMP" &&
            effect.EvidenceStatus == "partially-transcribed");
    }

    [Fact]
    public void RejectsDuplicateEffectIdentifiers()
    {
        const string json = """
        {
          "schemaVersion":"0.1","product":{"manufacturer":"BOSS","model":"GT-1"},
          "status":"partial",
          "blockFamilies":[{"id":"FX1","label":"FX1","kind":"multi","status":"documented"}],
          "effects":[
            {"name":"A-B","blocks":["FX1"],"status":"family-listed","parameters":[]},
            {"name":"A B","blocks":["FX1"],"status":"family-listed","parameters":[]}
          ]
        }
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsUnknownBlockReference()
    {
        const string json = """
        {
          "schemaVersion":"0.1","product":{"manufacturer":"BOSS","model":"GT-1"},
          "status":"partial",
          "blockFamilies":[{"id":"FX1","label":"FX1","kind":"multi","status":"documented"}],
          "effects":[{"name":"COMP","blocks":["FX9"],"status":"family-listed","parameters":[]}]
        }
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsInvertedParameterRange()
    {
        const string json = """
        {
          "schemaVersion":"0.1","product":{"manufacturer":"BOSS","model":"GT-1"},
          "status":"partial",
          "blockFamilies":[{"id":"FX1","label":"FX1","kind":"multi","status":"documented"}],
          "effects":[{"name":"COMP","blocks":["FX1"],"status":"partially-transcribed",
            "parameters":[{"name":"LEVEL","type":"integer","min":100,"max":0,"status":"documented"}]}]
        }
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsMalformedJson()
    {
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => _loader.Load("{ invalid"));
    }
}