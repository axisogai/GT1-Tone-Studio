using System.Buffers.Binary;
using System.Text;
using GT1.Editor.Infrastructure.VisualAssets;
using Xunit;

namespace GT1.Editor.Tests.VisualAssets;

public sealed class VisualAssetCatalogAuditorTests
{
    [Fact]
    public void AuditsAllAssetsAndProducesIndependentAggregateCounts()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            File.WriteAllBytes(Path.Combine(root, "valid.png"), CreatePng());
            File.WriteAllBytes(Path.Combine(root, "broken.png"), [1, 2, 3, 4]);
            var catalog = CreateCatalog(
                Asset("valid", "valid.png"),
                Asset("missing", "missing.png"),
                Asset("broken", "broken.png"),
                Asset("unsafe", "../outside.png"));

            var result = new VisualAssetCatalogAuditor(new VisualAssetPathResolver(root)).Audit(catalog);

            Assert.Equal(4, result.Entries.Count);
            Assert.Equal(new VisualAssetAuditSummary(
                TotalAssets: 4,
                AvailableFiles: 2,
                MissingFiles: 1,
                InvalidPaths: 1,
                ValidPngFiles: 1,
                InvalidPngFiles: 1), result.Summary);

            Assert.True(result.Entries[0].IsPngValid);
            Assert.Equal((uint)32, result.Entries[0].Width);
            Assert.Equal((uint)24, result.Entries[0].Height);
            Assert.Equal(VisualAssetFileStatus.Missing, result.Entries[1].FileStatus);
            Assert.Null(result.Entries[1].PngStatus);
            Assert.Equal(PngInspectionStatus.Invalid, result.Entries[2].PngStatus);
            Assert.Equal(VisualAssetFileStatus.InvalidFileName, result.Entries[3].FileStatus);
            Assert.Null(result.Entries[3].PngStatus);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void EmptyCatalogProducesZeroCounts()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var result = new VisualAssetCatalogAuditor(new VisualAssetPathResolver(root))
                .Audit(CreateCatalog());

            Assert.Empty(result.Entries);
            Assert.Equal(new VisualAssetAuditSummary(0, 0, 0, 0, 0, 0), result.Summary);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private static VisualAsset Asset(string id, string fileName) =>
        new(id, fileName, "/ignored/source/" + fileName,
            "pedal-or-processor", "unverified", "metadata-pending");

    private static VisualAssetCatalog CreateCatalog(params VisualAsset[] assets) =>
        new("1.0", assets, new Dictionary<string, string>(),
            Array.Empty<VisualAssetBinding>(), Array.Empty<string>());

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "GT1-VisualAudit-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static byte[] CreatePng()
    {
        using var output = new MemoryStream();
        output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var ihdr = new byte[13];
        BinaryPrimitives.WriteUInt32BigEndian(ihdr.AsSpan(0, 4), 32);
        BinaryPrimitives.WriteUInt32BigEndian(ihdr.AsSpan(4, 4), 24);
        ihdr[8] = 8;
        ihdr[9] = 6;
        WriteChunk(output, "IHDR", ihdr);
        WriteChunk(output, "IDAT", [0x78, 0x9C, 0x03, 0x00, 0x00, 0x00, 0x00, 0x01]);
        WriteChunk(output, "IEND", []);
        return output.ToArray();
    }

    private static void WriteChunk(Stream output, string type, byte[] data)
    {
        Span<byte> length = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(length, (uint)data.Length);
        output.Write(length);
        var typeBytes = Encoding.ASCII.GetBytes(type);
        output.Write(typeBytes);
        output.Write(data);
        var crc = 0xFFFFFFFFu;
        foreach (var value in typeBytes.Concat(data))
        {
            crc ^= value;
            for (var bit = 0; bit < 8; bit++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
        }
        Span<byte> crcBytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(crcBytes, crc ^ 0xFFFFFFFFu);
        output.Write(crcBytes);
    }
}
