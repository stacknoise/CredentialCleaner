using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Sätze der Bestätigung, abhängig von der Auswahl.</summary>
public sealed class CleanupTexts(ITexts texts, ImmutableArray<AssessedEntry> selection)
{
    private const string OneTitle = "Cleanup_OneTitle";
    private const string ManyTitle = "Cleanup_ManyTitle";
    private const string OneRemove = "Cleanup_OneRemove";
    private const string ManyRemove = "Cleanup_ManyRemove";
    private const string OnePartial = "Cleanup_OnePartial";
    private const string ManyPartial = "Cleanup_ManyPartial";
    private const string NoBackupOne = "Cleanup_OneNoBackup";
    private const string NoBackupMany = "Cleanup_ManyNoBackup";

    private int Partial =>
        selection.Count(entry => entry.Entry.Id.Type.Restorability() is not Restorability.Full);

    public string Title => texts.Count(OneTitle, ManyTitle, selection.Length);

    public string RemoveLabel => texts.Count(OneRemove, ManyRemove, selection.Length);

    public string PartialTitle => texts.Count(OnePartial, ManyPartial, Partial);

    public bool HasPartial => Partial > default(int);

    public string NoBackupWarning => texts.Count(NoBackupOne, NoBackupMany, selection.Length);
}

/// <summary>Zahlen und Sätze nach dem Löschen.</summary>
public sealed record CleanupSummary(string Title, string Subtitle, int Removed, int Skipped, int Failed, string BackupNote)
{
    private const string TitleKey = "Result_Title";
    private const string AllRemoved = "Result_AllRemoved";
    private const string Unchanged = "Result_Unchanged";
    private const string WithBackup = "Result_WithBackup";
    private const string WithoutBackup = "Result_WithoutBackup";

    public static CleanupSummary Empty { get; } =
        new(string.Empty, string.Empty, default, default, default, string.Empty);

    public static CleanupSummary From(CleanupReport report, ITexts texts)
    {
        ArgumentNullException.ThrowIfNull(report);
        var removed = report.Outcomes.Count(outcome => outcome.Error is null);
        var skipped = report.Outcomes.Count(outcome => outcome.IsSkipped);
        var remaining = report.Outcomes.Length - removed;
        return new CleanupSummary(
            texts.Format(TitleKey, removed, report.Outcomes.Length),
            remaining == default ? texts.Find(AllRemoved) : texts.Format(Unchanged, remaining),
            removed,
            skipped,
            remaining - skipped,
            texts.Find(report.BackupId is null ? WithoutBackup : WithBackup));
    }
}
