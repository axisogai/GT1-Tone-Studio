namespace GT1.Editor.Core.ImpulseResponses;

/// <summary>
/// Inspects RIFF/WAVE metadata without decoding or modifying source audio.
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

        try
        {
            if (stream.Length < 12)
                return IrInspectionResult.Unsupported("truncated-header", "The file is too short to contain a RIFF/WAVE header.");

            using var reader = new BinaryReader(stream, System.Text.Encoding.ASCII, leaveOpen: true);
            stream.Position = 0;

            if (reader.ReadUInt32() != Riff)
                return IrInspectionResult.Unsupported("not-riff", "The file is not a RIFF container.");

            var riffSize = reader.ReadUInt32();
            if (reader.ReadUInt32() != Wave)
                return IrInspectionResult.Unsupported("not-wave", "The RIFF container is not WAVE audio.");

            var declaredEnd = 8L + riffSize;
            if (riffSize < 4 || declaredEnd > stream.Length)
                return IrInspectionResult.Unsupported("invalid-riff-size", "The declared RIFF size exceeds the available file data or is invalid.");

            ushort? formatTag = null;
            ushort channels = 0;
            uint sampleRate = 0;
            uint byteRate = 0;
            ushort blockAlign = 0;
            ushort bitsPerSample = 0;
            long dataBytes = -1;
            var foundData = false;

            while (stream.Position < declaredEnd)
            {
                if (declaredEnd - stream.Position < 8)
                    return IrInspectionResult.Unsupported("truncated-chunk-header", "The RIFF container ends with an incomplete chunk header.");

                var chunkId = reader.ReadUInt32();
                var chunkSize = reader.ReadUInt32();
                var chunkStart = stream.Position;
                var chunkEnd = chunkStart + chunkSize;
                var paddedEnd = chunkEnd + (chunkSize & 1u);

                if (chunkEnd > declaredEnd || paddedEnd > declaredEnd || chunkEnd > stream.Length)
                    return IrInspectionResult.Unsupported("truncated-chunk", "A WAV chunk or its required padding extends beyond the declared RIFF data.");

                if (chunkId == Fmt)
                {
                    if (formatTag is not null)
                        return IrInspectionResult.Unsupported("duplicate-format-chunk", "The WAV file contains more than one format chunk.");
                    if (chunkSize < 16)
                        return IrInspectionResult.Unsupported("invalid-format-chunk", "The WAV format chunk is shorter than 16 bytes.");

                    formatTag = reader.ReadUInt16();
                    channels = reader.ReadUInt16();
                    sampleRate = reader.ReadUInt32();
                    byteRate = reader.ReadUInt32();
                    blockAlign = reader.ReadUInt16();
                    bitsPerSample = reader.ReadUInt16();
                }
                else if (chunkId == Data)
                {
                    if (foundData)
                        return IrInspectionResult.Unsupported("duplicate-data-chunk", "The WAV file contains more than one data chunk.");
                    foundData = true;
                    dataBytes = chunkSize;
                }

                stream.Position = paddedEnd;
            }

            if (formatTag is null || !foundData)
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
            var expectedByteRate = (ulong)sampleRate * expectedAlign;
            if (blockAlign != expectedAlign || blockAlign == 0 ||
                dataBytes % blockAlign != 0 || byteRate != expectedByteRate)
                return IrInspectionResult.Unsupported("invalid-frame-layout", "The WAV byte rate, block alignment or data length does not match its channel and sample format.");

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
            // Actual peak is unknown until the sample decoder runs.
            return new IrInspectionResult(true, null, null, format, dataBytes, null, warnings);
        }
        catch (EndOfStreamException)
        {
            return IrInspectionResult.Unsupported("truncated-file", "The WAV file ended unexpectedly while reading its metadata.");
        }
    }
}
