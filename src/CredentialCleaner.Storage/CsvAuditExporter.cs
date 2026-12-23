using System.Buffers;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Schreibt das Protokoll als CSV, das Excel öffnen kann.</summary>
public sealed class CsvAuditExporter : IAuditExporter
{
    private const string Header = "Zeit;Aktion;Typ;Ziel;Benutzer;Regeln;Fehler";
    private const string FieldSeparator = ";";
    private const string RuleSeparator = ", ";
    private const string Quote = "\"";
    private const string EscapedQuote = "\"\"";
    private const string TextMarker = "'";
    private const string TimeFormat = "O";
    private static readonly CompositeFormat AnalysisScope =
        CompositeFormat.Parse("Einträge geprüft: {0}, Vorschläge: {1}, Hinweise: {2}, geschützt: {3}");

    private static readonly CompositeFormat BackupScope =
        CompositeFormat.Parse("Einträge gesichert: {0}, davon ohne Kennwort: {1}");

    /// <summary>Beginnt ein Feld so, liest eine Tabellenkalkulation es als Formel.</summary>
    private static readonly SearchValues<char> FormulaStarts = SearchValues.Create('=', '+', '-', '@', '\t', '\r');

    public Result<string> Export(ImmutableArray<AuditEntry> entries, string path) =>
        FileGuard.Run(() =>
        {
            File.WriteAllLines(path, [Header, .. entries.Select(Line)], Encoding.UTF8);
            return path;
        });

    private static string Line(AuditEntry entry) =>
        string.Join(
            FieldSeparator,
            new[]
            {
                entry.Time.ToString(TimeFormat, CultureInfo.InvariantCulture),
                entry.Action.ToString(),
                entry.Entry?.Type.ToString() ?? string.Empty,
                entry.Entry?.Target ?? Describe(entry),
                entry.Entry?.UserName ?? string.Empty,
                string.Join(RuleSeparator, entry.Rules),
                entry.Error?.ToString() ?? string.Empty,
            }.Select(Field));

    /// <summary>Analysen und Sicherungen haben kein Ziel, dort steht ihr Umfang.</summary>
    private static string Describe(AuditEntry entry) => entry switch
    {
        { Analysis: { } run } => string.Format(
            CultureInfo.InvariantCulture, AnalysisScope, run.Checked, run.Suggestions, run.Hints, run.Protected),
        { Backup: { } backup } => string.Format(
            CultureInfo.InvariantCulture, BackupScope, backup.Entries, backup.WithoutPassword),
        _ => string.Empty,
    };

    private static string Field(string value)
    {
        var text = value.Length > default(int) && FormulaStarts.Contains(value[default]) ? TextMarker + value : value;
        return Quote + text.Replace(Quote, EscapedQuote, StringComparison.Ordinal) + Quote;
    }
}
