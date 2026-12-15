using GT1.Editor.Core.Presentation;
using Xunit;

namespace GT1.Editor.Tests.Presentation;

public sealed class AmplifierIllustrationResolverTests
{
    [Theory]
    [InlineData("Stack Crunch")]
    [InlineData("STACK CRUNCH")]
    [InlineData("HiGain Stack")]
    [InlineData("HiGAIN STACK")]
    public void ResolveFileName_UsesApprovedStackIllustration(string modelName)
    {
        Assert.Equal("boss-stack-4x2.png", AmplifierIllustrationResolver.ResolveFileName(modelName));
    }

    [Theory]
    [InlineData("Natural Clean")]
    [InlineData("Combo Crunch")]
    [InlineData("Power Drive")]
    [InlineData("Extreme Lead")]
    [InlineData(null)]
    [InlineData("")]
    public void ResolveFileName_DoesNotGuessOtherAmplifierModels(string? modelName)
    {
        Assert.Null(AmplifierIllustrationResolver.ResolveFileName(modelName));
    }
}
