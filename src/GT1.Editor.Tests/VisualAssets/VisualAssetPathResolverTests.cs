using GT1.Editor.Infrastructure.VisualAssets;
using Xunit;

namespace GT1.Editor.Tests.VisualAssets;

public sealed class VisualAssetPathResolverTests
{
    private static VisualAsset CreateAsset(string fileName) =>
        new("asset-test", fileName, "/untrusted/source/" + fileName,
            "pedal-or-processor", "unverified", "metadata-pending");

    [Fact]
    public void ResolvesExistingPngInsideConfiguredDirectory()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var filePath = Path.Combine(root, "pedal.png");
            File.WriteAllBytes(filePath, [137, 80, 78, 71]);

            var result = new VisualAssetPathResolver(root).Resolve(CreateAsset("pedal.png"));

            Assert.True(result.IsAvailable);
            Assert.Equal(VisualAssetFileStatus.Available, result.Status);
            Assert.Equal(filePath, result.FullPath);
            Assert.Null(result.Message);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void ResolvesExistingWebpInsideConfiguredDirectory()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var filePath = Path.Combine(root, "wah.webp");
            File.WriteAllBytes(filePath, "RIFF0000WEBP"u8.ToArray());

            var result = new VisualAssetPathResolver(root).Resolve(CreateAsset("wah.webp"));

            Assert.True(result.IsAvailable);
            Assert.Equal(VisualAssetFileStatus.Available, result.Status);
            Assert.Equal(VisualAssetImageFormat.Webp, result.Format);
            Assert.Equal(filePath, result.FullPath);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void ReportsUnsupportedImageExtensionSeparately()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var result = new VisualAssetPathResolver(root).Resolve(CreateAsset("pedal.jpg"));
            Assert.Equal(VisualAssetFileStatus.UnsupportedFormat, result.Status);
            Assert.Null(result.FullPath);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void ReportsMissingFileWithoutFailingCatalogResolution()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var result = new VisualAssetPathResolver(root).Resolve(CreateAsset("missing.png"));

            Assert.False(result.IsAvailable);
            Assert.Equal(VisualAssetFileStatus.Missing, result.Status);
            Assert.NotNull(result.FullPath);
            Assert.Contains("fallback", result.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Theory]
    [InlineData("../outside.png")]
    [InlineData(@"..\outside.png")]
    [InlineData("subfolder/pedal.png")]
    [InlineData("pedal.gif")]
    [InlineData("")]
    public void RejectsPathComponentsAndNonPngFiles(string fileName)
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var result = new VisualAssetPathResolver(root).Resolve(CreateAsset(fileName));

            Assert.False(result.IsAvailable);
            Assert.Equal(VisualAssetFileStatus.InvalidFileName, result.Status);
            Assert.Null(result.FullPath);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void DoesNotUseManifestSourcePathToEscapeConfiguredDirectory()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var asset = CreateAsset("pedal.png") with { SourcePath = Path.Combine(root, "..", "outside.png") };

            var result = new VisualAssetPathResolver(root).Resolve(asset);

            Assert.Equal(VisualAssetFileStatus.Missing, result.Status);
            Assert.Equal(Path.Combine(root, "pedal.png"), result.FullPath);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "GT1-VisualAssets-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}
