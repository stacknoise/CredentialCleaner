using CredentialCleaner.Domain;

namespace CredentialCleaner.Inspect;

/// <summary>Zählt die Ergebnisse. Die Ausgabe enthält weder Ziele noch Benutzernamen.</summary>
internal static class ReportSummary
{
    private const string Total = "Einträge";
    private const string Protected = "Geschützt";
    private const string Preselected = "Vorausgewählt";
    private const string TypeLabel = "Typ ";
    private const string FindingLabel = "Befund ";
    private const string Separator = ": ";

    public static string Format(AnalysisReport report)
    {
        var entries = report.Entries;
        IEnumerable<string> lines =
        [
            Line(Total, entries.Length),
            Line(Protected, entries.Count(assessed => assessed.IsProtected)),
            Line(Preselected, entries.Count(assessed => assessed.IsPreselected)),
            .. Count(TypeLabel, entries.Select(assessed => assessed.Entry.Id.Type.ToString())),
            .. Count(FindingLabel, entries.SelectMany(assessed => assessed.Findings).Select(Describe)),
        ];
        return string.Join(Environment.NewLine, lines);
    }

    private static string Describe(Finding finding) =>
        finding.IsPreselected ? finding.Rule + Separator + Preselected : finding.Rule.ToString();

    private static IEnumerable<string> Count(string label, IEnumerable<string> values) =>
        values
            .GroupBy(value => value)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => Line(label + group.Key, group.Count()));

    private static string Line(string label, int count) => label + Separator + count;
}
