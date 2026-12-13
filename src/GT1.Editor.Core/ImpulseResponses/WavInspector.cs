using System.Buffers.Binary;

namespace GT1.Editor.Core.ImpulseResponses;

/// <summary>
/// Inspects the RIFF/WAVE container without decoding or modifying source audio.
/// Supports PCM integer 16/24-bit and IEEE float 32-bit WAV files.
/// </summary>
public static class WavInspector
{
    private const uint Riff = 0x46464952; // RIFF
    private const uint Wave = 0x45564157; // WAVE
    private const uint Fmt = 0x20746D66;  // fmt 
    private const uint Data = 0x61746164; // data
    private const ushort Pcm = 1;
    private const ushort IeeeFloat = 3;

    public static IrInspectionResult Inspect(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            return Inspect(stream);
        }
        catch (FileNotFoundException)
        {
            return IrInspectionResult.Unsupported("file-not-found", "The WAV file was not found.");
        }
        catch (UnauthorizedAccessException)
        {
            return IrInspectionResult.Unsupported("access-denied", "The WAV file cannot be read.");
        }
        catch (IOException)
        {
            return IrInspectionResult.Unsupported("io-error", "The WAV file could not be read.");
        }
    }

    public static IrInspectionResult Inspect(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanRead || !stream.CanSeek)
            return IrInspectionResult.Unsupported("stream-not-seekable", "A readable, seekable stream is required.");

        if (stream.Length < 12)
            return IrInspectionResult.Unsupported("truncated-header", "The file is too short to contain a RIFF/WAVE header.");

        using var reader = new BinaryReader(stream, System.Text.Encoding.ASCII, leaveOpen: true);
        stream.Position = 0;

        if (reader.ReadUInt32() != Riff)
            return IrInspectionResult.Unsupported("not-riff", "The file is not a RIFF container.");

        var riffSize = reader.ReadUInt32();
        if (reader.ReadUInt32() != Wave)
            return IrInspectionResult.Unsupported("not-wave", "The RIFF container is not WAVE audio.");

        var declaredEnd = Math.Min(stream.Length, 8L + riffSize);
        if (declaredEnd < 12)
            return IrInspectionResult.Unsupported("invalid-riff-size", "The RIFF size is invalid.");

        ushort? formatTag = null;
        ushort channels = 0;
        uint sampleRate = 0;
        ushort blockAlign = 0;
        ushort bitsPerSample = 0;
        long dataBytes = -1;

        while (stream.Position + 8 <= declaredEnd)
        {
            var chunkId = reader.ReadUInt32();
            var chunkSize = reader.ReadUInt32();
            var chunkStart = stream.Position;
            var chunkEnd = chunkStart + chunkSize;
            if (chunkEnd > declaredEnd || chunkEnd > stream.Length)
                return IrInspectionResult.Unsupported("truncated-chunk", "A WAV chunk extends beyond the available file data.");

            if (chunkId == Fmt)
            {
                if (chunkSize < 16)
                    return IrInspectionResult.Unsupported("invalid-format-chunk", "The WAV format chunk is shorter than 16 bytes.");

                formatTag = reader.ReadUInt16();
                channels = reader.ReadUInt16();
                sampleRate = reader.ReadUInt32();
                _ = reader.ReadUInt32(); // byte rate
                blockAlign = reader.ReadUInt16();
                bitsPerSample = reader.ReadUInt16();
            }
            else if (chunkId == Data)
            {
                dataBytes = chunkSize;
            }

            stream.Position = chunkEnd + (chunkSize & 1);
        }

        if (formatTag is null || dataBytes < 0)
            return IrInspectionResult.Unsupported("missing-chunk", "The WAV file must contain both fmt and data chunks.");

        var encoding = formatTag switch
        {
            Pcm => IrSampleEncoding.PcmInteger,
            IeeeFloat => IrSampleEncoding.IeeeFloat,
            _ => (IrSampleEncoding?)null
        };

        if (encoding is null)
            return IrInspectionResult.Unsupported("unsupported-encoding", "Only uncompressed PCM and IEEE float WAV files are supported.");

        if (channels is < 1 or > 2)
            return IrInspectionResult.Unsupported("unsupported-channel-count", "Only mono and stereo IR files are supported.");

        if (sampleRate is < 8000 or > 192000)
            return IrInspectionResult.Unsupported("unsupported-sample-rate", "The WAV sample rate must be between 8 kHz and 192 kHz.");

        var supportedBits = encoding == IrSampleEncoding.PcmInteger
            ? bitsPerSample is 16 or 24
            : bitsPerSample == 32;
        if (!supportedBits)
            return IrInspectionResult.Unsupported("unsupported-bit-depth", "Supported formats are PCM 16/24-bit and IEEE float 32-bit.");

        var expectedAlign = channels * (bitsPerSample / 8);
        if (blockAlign != expectedAlign || blockAlign == 0 || dataBytes % blockAlign != 0)
            return IrInspectionResult.Unsupported("invalid-frame-layout", "The WAV data chunk does not match its channel and sample format.");

        var frames = dataBytes / blockAlign;
        if (frames == 0)
            return IrInspectionResult.Unsupported("empty-audio", "The WAV data chunk contains no audio frames.");

        var warnings = new List<string>();
        var duration = (double)frames / sampleRate;
        if (duration > 2.0)
            warnings.Add("IR duration exceeds the initial 2-second review threshold.");
        if (duration < 0.01)
            warnings.Add("IR duration is unusually short.");

        var format = new IrAudioFormat((int)sampleRate, channels, bitsPerSample, encoding.Value, frames);
        return new IrInspectionResult(true, null, null, format, dataBytes, 0d, warnings);
    }
}
