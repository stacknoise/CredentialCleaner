using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace CredentialCleaner.App.Tests;

/// <summary>Farbwerte stehen nur unter App/Themes, alles andere verwendet Ressourcenschlüssel.</summary>
public sealed partial class ColorUsageTests
{
    private const char MarkupExtensionStart = '{';

    [Fact]
    public void Xaml_uses_only_resources_for_colors() =>
        Assert.Empty(AppSources.FindXamlOutsideThemes().SelectMany(FindColorValues));

    [Fact]
    public void Code_contains_no_color_values() =>
        Assert.DoesNotContain(
            AppSources.FindCodeOutsideThemes(),
            path => ColorInCode().IsMatch(File.ReadAllText(path)));

    private static IEnumerable<string> FindColorValues(string path) =>
        XDocument.Load(path).Descendants()
            .SelectMany(element => element.Attributes())
            .Where(IsColorValue)
            .Select(attribute => $"{path}{attribute}");

    private static bool IsColorValue(XAttribute attribute) =>
        HexColor().IsMatch(attribute.Value)
        || (ColorProperty().IsMatch(attribute.Name.LocalName) && !attribute.Value.StartsWith(MarkupExtensionStart));

    [GeneratedRegex("^#[0-9A-Fa-f]{3,8}$")]
    private static partial Regex HexColor();

    [GeneratedRegex("(Foreground|Background|Brush|Fill|Stroke|Color)$")]
    private static partial Regex ColorProperty();

    [GeneratedRegex("#[0-9A-Fa-f]{6}|Color\\.FromArgb|\\bColors\\.")]
    private static partial Regex ColorInCode();
}
