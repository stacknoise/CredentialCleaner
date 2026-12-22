using System.Xml.Linq;

namespace CredentialCleaner.App.Tests;

/// <summary>Liest die Quelldateien der App, ohne die Oberfläche zu starten.</summary>
internal static class AppSources
{
    private const string AppDirectory = "src/CredentialCleaner.App";
    private const string ThemeDirectory = "Themes";
    private const string XamlExtension = ".xaml";
    private const string XamlPattern = "*" + XamlExtension;
    private const string CodePattern = "*.cs";
    private const string KeyAttribute = "Key";
    private const string ColorAttribute = "Color";

    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";
    private static readonly string[] IgnoredDirectories = ["bin", "obj", ThemeDirectory];
    private static readonly string Root = RepositoryPath.Of(AppDirectory);

    public static IReadOnlyDictionary<string, string> ReadTheme(string theme) =>
        XDocument.Load(Path.Combine(Root, ThemeDirectory, theme + XamlExtension))
            .Root!.Elements()
            .ToDictionary(
                brush => brush.Attribute(Xaml + KeyAttribute)!.Value,
                brush => brush.Attribute(ColorAttribute)!.Value);

    public static IEnumerable<string> FindThemes() =>
        Directory.EnumerateFiles(Path.Combine(Root, ThemeDirectory), XamlPattern)
            .Select(path => Path.GetFileNameWithoutExtension(path));

    public static IEnumerable<string> FindXamlOutsideThemes() => FindOutsideThemes(XamlPattern);

    public static IEnumerable<string> FindCodeOutsideThemes() => FindOutsideThemes(CodePattern);

    private static IEnumerable<string> FindOutsideThemes(string pattern) =>
        Directory.EnumerateFiles(Root, pattern, SearchOption.AllDirectories)
            .Where(path => !IgnoredDirectories.Contains(TopDirectory(path)));

    private static string TopDirectory(string path) =>
        Path.GetRelativePath(Root, path).Split(Path.DirectorySeparatorChar).First();
}
