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
            Assert.Null(result.PeakEstimate);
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

    [Theory]
    [InlineData(8000u, true)]
    [InlineData(192000u, true)]
    [InlineData(7999u, false)]
    [InlineData(192001u, false)]
    public void Inspect_EnforcesSampleRateBoundaries(uint rate, bool supported)
    {
        using var stream = CreateWave(1, 1, rate, 16, 100);
        Assert.Equal(supported, WavInspector.Inspect(stream).IsSupported);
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
        Assert.Equal("invalid-riff-size", result.ErrorCode);
    }

    [Fact]
    public void Inspect_RejectsRiffSizeLargerThanFile()
    {
        using var stream = CreateWave(1, 1, 48000, 16, 10);
        stream.Position = 4;
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: true))
            writer.Write(uint.MaxValue);

        var result = WavInspector.Inspect(stream);
        Assert.False(result.IsSupported);
        Assert.Equal("invalid-riff-size", result.ErrorCode);
    }

    [Fact]
    public void Inspect_RejectsInvalidByteRate()
    {
        using var stream = CreateWave(1, 1, 48000, 16, 10);
        stream.Position = 28;
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: true))
            writer.Write(1u);

        var result = WavInspector.Inspect(stream);
        Assert.False(result.IsSupported);
        Assert.Equal("invalid-frame-layout", result.ErrorCode);
    }

    [Fact]
    public void Inspect_RejectsUnsupportedChannelCount()
    {
        using var stream = CreateWave(1, 3, 48000, 16, 10);
        var result = WavInspector.Inspect(stream);
        Assert.False(result.IsSupported);
        Assert.Equal("unsupported-channel-count", result.ErrorCode);
    }

    [Fact]
    public void Inspect_RejectsInvalidBlockAlignment()
    {
        using var stream = CreateWave(1, 1, 48000, 16, 10);
        stream.Position = 32;
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: true))
            writer.Write((ushort)4);

        var result = WavInspector.Inspect(stream);
        Assert.False(result.IsSupported);
        Assert.Equal("invalid-frame-layout", result.ErrorCode);
    }

    [Fact]
    public void Inspect_RejectsNonSeekableStream()
    {
        using var inner = CreateWave(1, 1, 48000, 16, 10);
        using var stream = new NonSeekableStream(inner);
        var result = WavInspector.Inspect(stream);
        Assert.False(result.IsSupported);
        Assert.Equal("stream-not-seekable", result.ErrorCode);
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

    private sealed class NonSeekableStream(Stream inner) : Stream
    {
        public override bool CanRead => inner.CanRead;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count) => inner.Read(buffer, offset, count);
        public override int Read(Span<byte> buffer) => inner.Read(buffer);
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        protected override void Dispose(bool disposing) { if (disposing) inner.Dispose(); base.Dispose(disposing); }
        public override void Flush() => throw new NotSupportedException();
    }
}
