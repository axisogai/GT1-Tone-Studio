using GT1.Editor.Infrastructure.VisualAssets;
using Xunit;

namespace GT1.Editor.Tests.VisualAssets;

public sealed class VisualAssetCatalogLoaderTests
{
    private readonly VisualAssetCatalogLoader _loader = new();

    private static string ReadFixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));

    private const string EmptyBindingsJson = """
    {
      "schemaVersion":"1.0.0",
      "policy":{
        "domainStateIsAuthoritative":true,
        "assetMappingRequiresApproval":true,
        "realWorldProductNameIsNotGt1EffectEvidence":true,
        "unapprovedAssetsAreSelectable":false,
        "originalAssetsAreImmutable":true
      },
      "fallbacks":{"unknown":"builtin:generic"},
      "bindings":[]
    }
    """;

    [Fact]
    public void LoadsManifestAssetsAndApprovedOctaviaBinding()
    {
        var catalog = _loader.Load(
            ReadFixture("asset-manifest.v1.json"),
            ReadFixture("visual-bindings.v1.json"));

        Assert.Equal("1.0.0", catalog.SchemaVersion);
        Assert.Equal(39, catalog.Assets.Count);
        Assert.Equal(18, catalog.Assets.Count(x => x.Category == "amplifier"));
        Assert.Equal(19, catalog.Assets.Count(x => x.Category == "pedal-or-processor"));
        Assert.Equal(2, catalog.Assets.Count(x => x.Category == "expression-pedal"));
        var binding = Assert.Single(catalog.Bindings);
        Assert.Equal("real-tycobrahe-octavia", binding.AssetId);
        Assert.Equal("OD_DS", binding.TargetBlockId);
        Assert.Equal("OCT_FUZZ", binding.TargetEffectTypeId);
        Assert.Equal("illustrative", binding.Relationship);
        Assert.True(binding.IsSelectable);
        Assert.All(catalog.Assets, asset => Assert.Equal("unverified", asset.View));
    }

    [Fact]
    public void LoadsRealEquipmentCategoriesAndWebpAssetsWithoutBindings()
    {
        const string manifest = """
        {
          "schemaVersion":"1.0.0",
          "assets":[
            {"id":"wah-1","fileName":"cry-baby.webp","sourcePath":"/library/cry-baby.webp","category":"wah","view":"perspective"},
            {"id":"rack-1","fileName":"dbx-160x.webp","sourcePath":"/library/dbx-160x.webp","category":"rack-processor","view":"front"},
            {"id":"cab-1","fileName":"cabinet.png","sourcePath":"/library/cabinet.png","category":"cabinet","view":"front"}
          ]
        }
        """;

        var catalog = _loader.Load(manifest, EmptyBindingsJson);

        Assert.Equal(3, catalog.Assets.Count);
        Assert.Equal(new[] { "wah", "rack-processor", "cabinet" },
            catalog.Assets.Select(x => x.Category));
        Assert.Empty(catalog.Bindings);
    }

    [Fact]
    public void RejectsDuplicateAssetIdentifiers()
    {
        const string manifest = """
        {
          "schemaVersion":"1.0.0",
          "assets":[
            {"id":"same","fileName":"one.png","sourcePath":"/one.png","category":"amplifier"},
            {"id":"same","fileName":"two.png","sourcePath":"/two.png","category":"amplifier"}
          ]
        }
        """;

        Assert.Throws<InvalidDataException>(() =>
            _loader.Load(manifest, EmptyBindingsJson));
    }

    [Fact]
    public void RejectsPolicyThatAllowsUnapprovedAssets()
    {
        var bindings = ReadFixture("visual-bindings.v1.json")
            .Replace("\"unapprovedAssetsAreSelectable\": false",
                     "\"unapprovedAssetsAreSelectable\": true",
                     StringComparison.Ordinal);

        Assert.Throws<InvalidDataException>(() =>
            _loader.Load(ReadFixture("asset-manifest.v1.json"), bindings));
    }

    [Fact]
    public void RejectsExactBindingWithoutApproval()
    {
        const string bindings = """
        {
          "schemaVersion":"1.0.0",
          "policy":{
            "domainStateIsAuthoritative":true,
            "assetMappingRequiresApproval":true,
            "realWorldProductNameIsNotGt1EffectEvidence":true,
            "unapprovedAssetsAreSelectable":false,
            "originalAssetsAreImmutable":true
          },
          "fallbacks":{"unknown":"builtin:generic"},
          "bindings":[{
            "assetId":"gt1-visual-001",
            "relationship":"exact",
            "approvalStatus":"unreviewed",
            "viewPreference":"any"
          }]
        }
        """;

        Assert.Throws<InvalidDataException>(() =>
            _loader.Load(ReadFixture("asset-manifest.v1.json"), bindings));
    }

    [Fact]
    public void RejectsApprovedBindingWithoutEvidence()
    {
        const string bindings = """
        {
          "schemaVersion":"1.0.0",
          "policy":{
            "domainStateIsAuthoritative":true,
            "assetMappingRequiresApproval":true,
            "realWorldProductNameIsNotGt1EffectEvidence":true,
            "unapprovedAssetsAreSelectable":false,
            "originalAssetsAreImmutable":true
          },
          "fallbacks":{"unknown":"builtin:generic"},
          "bindings":[{
            "assetId":"gt1-visual-001",
            "relationship":"illustrative",
            "approvalStatus":"approved",
            "viewPreference":"any"
          }]
        }
        """;

        Assert.Throws<InvalidDataException>(() =>
            _loader.Load(ReadFixture("asset-manifest.v1.json"), bindings));
    }
}
