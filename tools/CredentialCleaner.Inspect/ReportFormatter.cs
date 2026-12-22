using System.Globalization;
using System.Text;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Inspect;

/// <summary>Macht aus dem Ergebnis der Analyse lesbaren Text.</summary>
internal static class ReportFormatter
{
    private const string Separator = " | ";
    private const string DateFormat = "yyyy-MM-dd";
    private const string NoDate = "ohne Datum";
    private const string Protected = "geschützt";
    private const string Preselected = "[x] ";
    private const string NotSelected = "[ ] ";
    private const string SameAs = " wie ";
    private const string CountLabel = " Einträge, vorausgewählt: ";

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
                entry.Id.Target,
                entry.Id.UserName,
                entry.LastWritten?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? NoDate,
                .. assessed.IsProtected ? [Protected] : details,
            ]);
    }

    private static string Describe(Finding finding) =>
        finding.SameAs is { } other
            ? finding.Rule + SameAs + other.Target
            : finding.Rule.ToString();
}
