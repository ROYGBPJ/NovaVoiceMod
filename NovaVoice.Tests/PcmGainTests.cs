using NovaVoice.Audio;
using Xunit;

namespace NovaVoice.Tests;

public sealed class PcmGainTests
{
    [Fact]
    public void ZeroGainSilencesSamples()
    {
        byte[] samples = [0x10, 0x27, 0xF0, 0xD8]; // 10000, -10000
        PcmGain.Apply(samples, 0f);
        Assert.Equal(new byte[] { 0, 0, 0, 0 }, samples);
    }

    [Fact]
    public void UnityGainPreservesSamples()
    {
        byte[] samples = [0x10, 0x27, 0xF0, 0xD8];
        var original = samples.ToArray();
        PcmGain.Apply(samples, 1f);
        Assert.Equal(original, samples);
    }

    [Fact]
    public void GainClampsInsteadOfOverflowing()
    {
        byte[] samples = [0xFF, 0x7F, 0x00, 0x80];
        PcmGain.Apply(samples, 4f);
        Assert.Equal(new byte[] { 0xFF, 0x7F, 0x00, 0x80 }, samples);
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(4.1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void InvalidGainIsRejected(float gain)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PcmGain.Apply(new byte[2], gain));
    }

    [Fact]
    public void TrailingIncompleteSampleIsIgnored()
    {
        byte[] samples = [0x10, 0x27, 0xAA];
        PcmGain.Apply(samples, 0f);
        Assert.Equal(new byte[] { 0, 0, 0xAA }, samples);
    }
}
