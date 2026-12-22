using System.Globalization;
using System.Text;

namespace CredentialCleaner.Notices;

/// <summary>Bildet aus den Komponenten die lesbare Fassung. Gleiche Texte erscheinen nur einmal.</summary>
internal static class MarkdownFormat
{
    private const string Separator = ", ";
    private const string BlankLine = "\n\n";
    private const string LicenseTitle = "Lizenztext";
    private const string NoticeTitle = "Hinweise";

    /// <summary>Komponente, Adresse, Version, Lizenz, Urheber.</summary>
    private static readonly CompositeFormat Row = CompositeFormat.Parse("| [{0}]({1}) | {2} | {3} | {4} |");

    /// <summary>Titel, Komponenten, Text.</summary>
    private static readonly CompositeFormat Section = CompositeFormat.Parse("## {0}: {1}\n\n~~~~text\n{2}\n~~~~");

    private static readonly string Header = string.Join(
        TextFile.LineFeed,
        "# Verwendungsnachweis",
        "",
        "Diese Komponenten werden mit CredentialCleaner ausgeliefert. Die Datei wird erzeugt, Änderungen von Hand gehen verloren:",
        "`dotnet run --project tools/CredentialCleaner.Notices`",
        "",
        "| Komponente | Version | Lizenz | Urheber |",
        "| --- | --- | --- | --- |");

    public static string Render(IReadOnlyList<ShippedComponent> components)
    {
        var rows = components.Select(RenderRow);
        var licenses = RenderTexts(LicenseTitle, components, component => component.LicenseText);
        var notices = RenderTexts(NoticeTitle, components, component => component.NoticeText);
        return string.Join(BlankLine, licenses.Concat(notices).Prepend(string.Join(TextFile.LineFeed, rows.Prepend(Header))));
    }

    private static string RenderRow(ShippedComponent component) =>
        string.Format(
            CultureInfo.InvariantCulture,
            Row,
            component.Name,
            component.Url,
            component.Version,
            component.License,
            component.Copyright);

    private static IEnumerable<string> RenderTexts(
        string title,
        IEnumerable<ShippedComponent> components,
        Func<ShippedComponent, string?> selectText) =>
        components
            .Where(component => selectText(component) is not null)
            .GroupBy(selectText, component => component.Name)
            .Select(group => string.Format(
                CultureInfo.InvariantCulture, Section, title, string.Join(Separator, group), group.Key));
}
