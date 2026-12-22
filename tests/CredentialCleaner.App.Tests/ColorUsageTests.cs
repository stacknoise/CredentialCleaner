using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace CredentialCleaner.App.Tests;

/// <summary>Farbwerte stehen nur unter App/Themes, alles andere verwendet Ressourcenschlüssel.</summary>
public sealed partial class ColorUsageTests
{
    private const string SetterProperty = "Property";
    private const string SetterValue = "Value";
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
            .SelectMany(ReadProperties)
            .Where(property => IsColorValue(property.Name, property.Value))
            .Select(property => $"{path}{property}");

    /// <summary>Attribute, Setter und Text in Eigenschaftselementen wie Grid.Background.</summary>
    private static IEnumerable<(string Name, string Value)> ReadProperties(XElement element) =>
        element.Attributes()
            .Select(attribute => (attribute.Name.LocalName, attribute.Value))
            .Append((element.Attribute(SetterProperty)?.Value ?? string.Empty, element.Attribute(SetterValue)?.Value ?? string.Empty))
            .Concat(element.Nodes().OfType<XText>().Select(text => (element.Name.LocalName, text.Value.Trim())));

    private static bool IsColorValue(string name, string value) =>
        HexColor().IsMatch(value)
        || (ColorProperty().IsMatch(name) && !string.IsNullOrEmpty(value) && !value.StartsWith(MarkupExtensionStart));

    [GeneratedRegex("^#[0-9A-Fa-f]{3,8}$")]
    private static partial Regex HexColor();

    [GeneratedRegex("(Foreground|Background|Brush|Fill|Stroke|Color)$")]
    private static partial Regex ColorProperty();

    [GeneratedRegex("#[0-9A-Fa-f]{6}|\\bFromArgb\\b|\\bColors\\.")]
    private static partial Regex ColorInCode();
}
