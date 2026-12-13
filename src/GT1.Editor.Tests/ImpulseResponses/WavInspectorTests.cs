using System.Buffers.Binary;
using GT1.Editor.Core.ImpulseResponses;
using Xunit;

namespace GT1.Editor.Tests.ImpulseResponses;

public sealed class WavInspectorTests
{
    [Theory]
    [InlineData((ushort)1, (ushort)16, true)]
    [InlineData((ushort)1, (ushort)24, true)]
    [InlineData((ushort)3, (ushort)32, true)]
    [InlineData((ushort)1, (ushort)8, false)]
    [InlineData((ushort)3, (ushort)16, false)]
    public void Inspect_ValidatesSupportedAndUnsupportedEncodings(ushort tag, ushort bits, bool supported)
    {
        using var stream = CreateWave(tag, 1, 48000, bits, 480);
        var result = WavInspector.Inspect(stream);

        Assert.Equal(supported, result.IsSupported);
        if (supported)
        {
            Assert.Equal(48000, result.Format!.SampleRate);
            Assert.Equal(480, result.Format.FrameCount);
            Assert.Equal(0.01, result.Format.DurationSeconds, 6);
        }
    }

    [Fact]
    public void Inspect_AcceptsStereoPcm24()
    {
        using var stream = CreateWave(1, 2, 44100, 24, 441);
        var result = WavInspector.Inspect(stream);

        Assert.True(result.IsSupported);
        Assert.Equal(2, result.Format!.ChannelCount);
        Assert.Equal(24, result.Format.BitsPerSample);
    }

    [Fact]
    public void Inspect_RejectsNonWaveData()
    {
        using var stream = new MemoryStream(new byte[32]);
        var result = WavInspector.Inspect(stream);

        Assert.False(result.IsSupported);
        Assert.Equal("not-riff", result.ErrorCode);
    }

    [Fact]
    public void Inspect_RejectsTruncatedDataChunk()
    {
        using var stream = CreateWave(1, 1, 48000, 16, 10);
        stream.SetLength(stream.Length - 2);
        var result = WavInspector.Inspect(stream);

        Assert.False(result.IsSupported);
        Assert.Equal("truncated-chunk", result.ErrorCode);
    }

    private static MemoryStream CreateWave(ushort format, ushort channels, uint rate, ushort bits, int frames)
    {
        var bytesPerSample = bits / 8;
        var blockAlign = (ushort)(channels * bytesPerSample);
        var dataSize = frames * blockAlign;
        var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: true))
        {
            writer.Write(0x46464952u);
            writer.Write((uint)(36 + dataSize));
            writer.Write(0x45564157u);
            writer.Write(0x20746D66u);
            writer.Write(16u);
            writer.Write(format);
            writer.Write(channels);
            writer.Write(rate);
            writer.Write(rate * blockAlign);
            writer.Write(blockAlign);
            writer.Write(bits);
            writer.Write(0x61746164u);
            writer.Write((uint)dataSize);
            writer.Write(new byte[dataSize]);
        }
        stream.Position = 0;
        return stream;
    }
}
