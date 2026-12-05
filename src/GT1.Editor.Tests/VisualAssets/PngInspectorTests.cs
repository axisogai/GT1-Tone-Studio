using System.Buffers.Binary;
using System.Text;
using GT1.Editor.Infrastructure.VisualAssets;
using Xunit;

namespace GT1.Editor.Tests.VisualAssets;

public sealed class PngInspectorTests
{
    private readonly PngInspector _inspector = new();

    [Fact]
    public void ReadsDimensionsAndFormatFromStructurallyValidPng()
    {
        using var stream = new MemoryStream(CreatePng(640, 480));

        var result = _inspector.Inspect(stream);

        Assert.True(result.IsStructurallyValid);
        Assert.Equal((uint)640, result.Width);
        Assert.Equal((uint)480, result.Height);
        Assert.Equal((byte)8, result.BitDepth);
        Assert.Equal((byte)6, result.ColorType);
        Assert.Equal(3, result.ChunkCount);
    }

    [Fact]
    public void RejectsInvalidSignature()
    {
        using var stream = new MemoryStream(new byte[32]);
        var result = _inspector.Inspect(stream);
        Assert.False(result.IsStructurallyValid);
        Assert.Contains("signature", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RejectsCorruptedChunkCrc()
    {
        var bytes = CreatePng(1, 1);
        bytes[bytes.Length - 5] ^= 0xFF;
        using var stream = new MemoryStream(bytes);

        var result = _inspector.Inspect(stream);

        Assert.False(result.IsStructurallyValid);
        Assert.Contains("CRC", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RejectsTruncatedFile()
    {
        var bytes = CreatePng(10, 10)[..^5];
        using var stream = new MemoryStream(bytes);
        Assert.False(_inspector.Inspect(stream).IsStructurallyValid);
    }

    [Fact]
    public void RejectsTrailingBytesAfterEndChunk()
    {
        var bytes = CreatePng(2, 2).Concat(new byte[] { 1 }).ToArray();
        using var stream = new MemoryStream(bytes);
        Assert.Contains("after IEND", _inspector.Inspect(stream).Error);
    }

    [Fact]
    public void RejectsInvalidDimensions()
    {
        using var stream = new MemoryStream(CreatePng(0, 1));
        Assert.False(_inspector.Inspect(stream).IsStructurallyValid);
    }

    private static byte[] CreatePng(uint width, uint height)
    {
        using var output = new MemoryStream();
        output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var ihdr = new byte[13];
        BinaryPrimitives.WriteUInt32BigEndian(ihdr.AsSpan(0, 4), width);
        BinaryPrimitives.WriteUInt32BigEndian(ihdr.AsSpan(4, 4), height);
        ihdr[8] = 8; ihdr[9] = 6;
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
        foreach (var b in typeBytes.Concat(data))
        {
            crc ^= b;
            for (var i = 0; i < 8; i++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
        }
        Span<byte> crcBytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(crcBytes, crc ^ 0xFFFFFFFFu);
        output.Write(crcBytes);
    }
}
