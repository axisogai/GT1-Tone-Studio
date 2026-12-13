namespace GT1.Editor.Core.ImpulseResponses;

public enum IrSampleEncoding
{
    PcmInteger,
    IeeeFloat
}

public sealed record IrAudioFormat(
    int SampleRate,
    int ChannelCount,
    int BitsPerSample,
    IrSampleEncoding Encoding,
    long FrameCount)
{
    public double DurationSeconds => SampleRate > 0 ? (double)FrameCount / SampleRate : 0d;

    public long BytesPerFrame => (long)ChannelCount * (BitsPerSample / 8);
}
