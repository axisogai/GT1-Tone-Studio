using System.Buffers.Binary;
using System.Text;

namespace GT1.Editor.Infrastructure.VisualAssets;

public enum PngInspectionStatus
{
    ValidStructure,
    Invalid
}

public sealed record PngInspectionResult(
    PngInspectionStatus Status,
    uint? Width,
    uint? Height,
    byte? BitDepth,
    byte? ColorType,
    byte? InterlaceMethod,
    long FileLength,
    int ChunkCount,
    string? Error)
{
    public bool IsStructurallyValid => Status == PngInspectionStatus.ValidStructure;
}

/// <summary>
/// Performs a bounded-memory structural PNG inspection. It validates the
/// signature, chunk boundaries, CRCs, IHDR fields, IDAT presence and IEND.
/// It does not decompress image pixels or modify the file.
/// </summary>
public sealed class PngInspector
{
    private static readonly byte[] Signature = [137, 80, 78, 71, 13, 10, 26, 10];
    private const int BufferSize = 8192;

    public PngInspectionResult Inspect(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            return Inspect(stream);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return Invalid(0, 0, $"Unable to read PNG file: {ex.Message}");
        }
    }

    public PngInspectionResult Inspect(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanRead || !stream.CanSeek)
            return Invalid(0, 0, "PNG inspection requires a readable, seekable stream.");

        var fileLength = stream.Length;
        stream.Position = 0;
        Span<byte> signature = stackalloc byte[8];
        if (!ReadExactly(stream, signature) || !signature.SequenceEqual(Signature))
            return Invalid(fileLength, 0, "Invalid PNG signature.");

        uint? width = null, height = null;
        byte? bitDepth = null, colorType = null, interlace = null;
        var chunkCount = 0;
        var seenHeader = false;
        var seenData = false;
        var seenEnd = false;
        var seenPalette = false;
        var buffer = new byte[BufferSize];

        while (stream.Position < fileLength)
        {
            Span<byte> chunkHeader = stackalloc byte[8];
            if (!ReadExactly(stream, chunkHeader))
                return Invalid(fileLength, chunkCount, "Truncated PNG chunk header.");

            var length = BinaryPrimitives.ReadUInt32BigEndian(chunkHeader[..4]);
            var typeBytes = chunkHeader[4..8];
            if (!IsChunkTypeValid(typeBytes))
                return Invalid(fileLength, chunkCount, "Invalid PNG chunk type.");
            var type = Encoding.ASCII.GetString(typeBytes);
            chunkCount++;

            if (length > fileLength - stream.Position - 4)
                return Invalid(fileLength, chunkCount, $"Chunk {type} exceeds the file boundary.");

            var expectedCrc = ReadUInt32(stream);
            // The CRC follows the chunk data, so restore to the data start.
            stream.Position -= 4;
            var crc = 0xFFFFFFFFu;
            crc = UpdateCrc(crc, typeBytes);

            if (type == "IHDR")
            {
                if (seenHeader || chunkCount != 1 || length != 13)
                    return Invalid(fileLength, chunkCount, "IHDR must be the first chunk and contain exactly 13 bytes.");
                Span<byte> ihdr = stackalloc byte[13];
                if (!ReadExactly(stream, ihdr))
                    return Invalid(fileLength, chunkCount, "Truncated IHDR chunk.");
                crc = UpdateCrc(crc, ihdr);
                width = BinaryPrimitives.ReadUInt32BigEndian(ihdr[..4]);
                height = BinaryPrimitives.ReadUInt32BigEndian(ihdr[4..8]);
                bitDepth = ihdr[8];
                colorType = ihdr[9];
                interlace = ihdr[12];
                if (width == 0 || height == 0 || !IsValidDepth(bitDepth.Value, colorType.Value) ||
                    ihdr[10] != 0 || ihdr[11] != 0 || interlace > 1)
                    return Invalid(fileLength, chunkCount, "IHDR contains invalid dimensions or format fields.");
                seenHeader = true;
            }
            else
            {
                if (!seenHeader)
                    return Invalid(fileLength, chunkCount, "IHDR is missing or not first.");
                if (type == "IDAT")
                {
                    if (seenEnd) return Invalid(fileLength, chunkCount, "IDAT appears after IEND.");
                    seenData = true;
                }
                else if (type == "PLTE")
                {
                    if (seenPalette || seenData || length == 0 || length > 768 || length % 3 != 0 ||
                        colorType == 0 || colorType == 4)
                        return Invalid(fileLength, chunkCount, "PLTE is duplicated, misplaced or has an invalid length.");
                    seenPalette = true;
                }
                else if (type == "IEND")
                {
                    if (length != 0 || !seenData)
                        return Invalid(fileLength, chunkCount, "IEND must be empty and follow image data.");
                    seenEnd = true;
                }
                else if (char.IsUpper(type[0]) && type is not ("tRNS" or "gAMA" or "cHRM" or "sRGB" or "iCCP" or "sBIT" or "bKGD" or "pHYs" or "tEXt" or "zTXt" or "iTXt" or "hIST" or "sPLT"))
                {
                    return Invalid(fileLength, chunkCount, $"Unknown critical PNG chunk '{type}'.");
                }
            }

            if (type != "IHDR")
            {
                uint remaining = length;
                while (remaining > 0)
                {
                    var take = (int)Math.Min((uint)buffer.Length, remaining);
                    var read = stream.Read(buffer, 0, take);
                    if (read == 0) return Invalid(fileLength, chunkCount, $"Truncated {type} chunk.");
                    crc = UpdateCrc(crc, buffer.AsSpan(0, read));
                    remaining -= (uint)read;
                }
            }

            Span<byte> crcBytes = stackalloc byte[4];
            if (!ReadExactly(stream, crcBytes))
                return Invalid(fileLength, chunkCount, $"Missing CRC for chunk {type}.");
            crc ^= 0xFFFFFFFFu;
            if (crc != BinaryPrimitives.ReadUInt32BigEndian(crcBytes))
                return Invalid(fileLength, chunkCount, $"CRC mismatch in chunk {type}.");

            if (seenEnd)
            {
                if (stream.Position != fileLength)
                    return Invalid(fileLength, chunkCount, "Unexpected bytes after IEND.");
                break;
            }
        }

        if (!seenHeader || !seenData || !seenEnd)
            return Invalid(fileLength, chunkCount, "PNG is incomplete: IHDR, IDAT or IEND is missing.");

        return new PngInspectionResult(PngInspectionStatus.ValidStructure, width, height,
            bitDepth, colorType, interlace, fileLength, chunkCount, null);
    }

    private static bool IsValidDepth(byte depth, byte color) => color switch
    {
        0 => depth is 1 or 2 or 4 or 8 or 16,
        2 => depth is 8 or 16,
        3 => depth is 1 or 2 or 4 or 8,
        4 => depth is 8 or 16,
        6 => depth is 8 or 16,
        _ => false
    };

    private static bool IsChunkTypeValid(ReadOnlySpan<byte> type) =>
        type.Length == 4 && type.ToArray().All(b => b is >= 65 and <= 90 or >= 97 and <= 122);

    private static uint ReadUInt32(Stream stream)
    {
        Span<byte> bytes = stackalloc byte[4];
        if (!ReadExactly(stream, bytes)) throw new EndOfStreamException();
        return BinaryPrimitives.ReadUInt32BigEndian(bytes);
    }

    private static bool ReadExactly(Stream stream, Span<byte> destination)
    {
        var offset = 0;
        while (offset < destination.Length)
        {
            var read = stream.Read(destination[offset..]);
            if (read == 0) return false;
            offset += read;
        }
        return true;
    }

    private static uint UpdateCrc(uint crc, ReadOnlySpan<byte> data)
    {
        foreach (var value in data)
        {
            crc ^= value;
            for (var bit = 0; bit < 8; bit++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
        }
        return crc;
    }

    private static PngInspectionResult Invalid(long length, int chunks, string error) =>
        new(PngInspectionStatus.Invalid, null, null, null, null, null, length, chunks, error);
}
