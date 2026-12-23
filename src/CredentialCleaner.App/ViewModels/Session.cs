using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Die Tabellen der App.</summary>
public enum TableKind
{
    Entries,
    AuditLog,
    Backups,
    Confirmation,
    Removal,
}

/// <summary>Was die Seiten einer Sitzung gemeinsam benutzen.</summary>
public sealed class Session(Result<CleanerSettings> settings)
{
    private const int LastColumn = 1;

    /// <summary>Ohne lesbare Einstellungen wird weder analysiert noch gespeichert.</summary>
    public Result<CleanerSettings> Settings { get; private set; } = settings;

    private readonly Dictionary<TableKind, IList<TableColumn>> _columns = [];

    private Task _lastChange = Task.CompletedTask;

    public AnalysisReport? Report { get; private set; }

    public DateTimeOffset AnalyzedAt { get; private set; }

    public HashSet<CredentialId> Selection { get; } = [];

    /// <summary>Filter, mit dem die Seite Einträge beim nächsten Öffnen startet.</summary>
    public RuleId? RequestedRule { get; set; }

    public event EventHandler? Changed;

    public void Use(CleanerSettings settings)
    {
        Settings = Result.Success(settings);
        Notify();
    }

    public void Show(AnalysisReport report, DateTimeOffset time)
    {
        ArgumentNullException.ThrowIfNull(report);
        Report = report;
        AnalyzedAt = time;
        Selection.Clear();
        Selection.UnionWith(report.Entries.Where(entry => entry.IsPreselected).Select(entry => entry.Entry.Id));
        Notify();
    }

    /// <summary>Entfernte Einträge verschwinden aus dem Ergebnis, ohne neu zu analysieren.</summary>
    public void Remove(IReadOnlySet<CredentialId> removed)
    {
        ArgumentNullException.ThrowIfNull(removed);
        Report = Report is null
            ? null
            : new AnalysisReport([.. Report.Entries.Where(entry => !removed.Contains(entry.Entry.Id))]);
        Selection.ExceptWith(removed);
        Notify();
    }

    /// <summary>Breiten und Sortierung einer Tabelle bleiben, bis das Programm endet.</summary>
    public Table Arrange(TableKind kind, Table table)
    {
        ArgumentNullException.ThrowIfNull(table);
        if (!_columns.TryGetValue(kind, out var columns))
        {
            columns = _columns[kind] = table.Columns;
            foreach (var column in columns.SkipLast(LastColumn))
            {
                column.CanResize = true;
            }
        }

        foreach (var row in table.Rows)
        {
            row.Cells = [.. row.Cells.Select((cell, index) => cell with { Column = columns[index] })];
        }

        return new Table(columns, table.Rows);
    }

    public void Notify() => Changed?.Invoke(this, EventArgs.Empty);

    /// <summary>
    /// Was Einträge, Sicherungen oder den Datenordner ändert, läuft nacheinander und abseits der Oberfläche,
    /// auch wenn die Seite dazwischen neu geöffnet wurde. Aufruf nur vom Thread der Oberfläche.
    /// </summary>
    public Task<T> ExclusiveAsync<T>(Func<Task<T>> work)
    {
        var next = AfterAsync(_lastChange, work);
        _lastChange = next;
        return next;
    }

    private static async Task<T> AfterAsync<T>(Task previous, Func<Task<T>> work)
    {
        await previous.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext
            | ConfigureAwaitOptions.SuppressThrowing);
        return await Task.Run(work);
    }
}
