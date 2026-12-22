using System.Drawing;

namespace CredentialCleaner.App.Tests;

/// <summary>Kontrastverhältnis nach WCAG 2.2.</summary>
internal static class Contrast
{
    private const double Flare = 0.05;
    private const double ChannelMaximum = 255;
    private const double LinearLimit = 0.04045;
    private const double LinearDivisor = 12.92;
    private const double GammaOffset = 0.055;
    private const double GammaDivisor = 1.055;
    private const double GammaExponent = 2.4;
    private const double RedWeight = 0.2126;
    private const double GreenWeight = 0.7152;
    private const double BlueWeight = 0.0722;

    public static double Between(string first, string second)
    {
        var luminances = new[] { Luminance(first), Luminance(second) };
        return (luminances.Max() + Flare) / (luminances.Min() + Flare);
    }

    private static double Luminance(string htmlColor)
    {
        var color = ColorTranslator.FromHtml(htmlColor);
        return (RedWeight * Linearize(color.R)) + (GreenWeight * Linearize(color.G)) + (BlueWeight * Linearize(color.B));
    }

    private static double Linearize(byte channel)
    {
        var value = channel / ChannelMaximum;
        return value <= LinearLimit
            ? value / LinearDivisor
            : Math.Pow((value + GammaOffset) / GammaDivisor, GammaExponent);
    }
}
