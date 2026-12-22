using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Inspect;

/// <summary>Macht aus dem Ergebnis der Analyse lesbaren Text.</summary>
internal static partial class ReportFormatter
{
    private const string Separator = " | ";
    private const string DateFormat = "yyyy-MM-dd";
    private const string NoDate = "ohne Datum";
    private const string Protected = "geschützt";
    private const string Preselected = "[x] ";
    private const string NotSelected = "[ ] ";
    private const string SameAs = " wie ";
    private const string CountLabel = " Einträge, vorausgewählt: ";
    private const string HiddenUser = "***@";
    private const string Unprintable = "?";

    public static string Format(AnalysisReport report)
    {
        var text = new StringBuilder();
        foreach (var assessed in report.Entries)
        {
            text.AppendLine(Line(assessed));
        }

        return text
            .Append(report.Entries.Length)
            .Append(CountLabel)
            .Append(report.Entries.Count(assessed => assessed.IsPreselected))
            .ToString();
    }

    private static string Line(AssessedEntry assessed)
    {
        var entry = assessed.Entry;
        var details = assessed.Findings.Select(Describe);
        return (assessed.IsPreselected ? Preselected : NotSelected) + string.Join(
            Separator,
            [
                entry.Id.Type.ToString(),
                Safe(entry.Id.Target),
                Safe(entry.Id.UserName),
                entry.LastWritten?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? NoDate,
                .. assessed.IsProtected ? [Protected] : details,
            ]);
    }

    private static string Describe(Finding finding) =>
        finding.SameAs is { } other
            ? finding.Rule + SameAs + Safe(other.Target)
            : finding.Rule.ToString();

    /// <summary>
    /// Im Benutzerteil einer Adresse kann ein Geheimnis stehen, und Steuerzeichen könnten Zeilen vortäuschen.
    /// </summary>
    private static string Safe(string value) =>
        ControlCharacter().Replace(UserPart().Replace(value, HiddenUser), Unprintable);

    [GeneratedRegex(@"(?<=://)[^/?#]*@", RegexOptions.CultureInvariant)]
    private static partial Regex UserPart();

    [GeneratedRegex(@"\p{C}", RegexOptions.CultureInvariant)]
    private static partial Regex ControlCharacter();
}
