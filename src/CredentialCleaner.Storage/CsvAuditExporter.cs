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

    private static string Describe(AuditEntry entry) =>
        entry.Analysis?.ToString() ?? entry.Backup?.ToString() ?? string.Empty;

    private static string Field(string value)
    {
        var text = value.Length > default(int) && FormulaStarts.Contains(value[default]) ? TextMarker + value : value;
        return Quote + text.Replace(Quote, EscapedQuote, StringComparison.Ordinal) + Quote;
    }
}
