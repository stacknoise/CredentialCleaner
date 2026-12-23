using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Tabellen vor und nach dem Löschen.</summary>
public sealed class CleanupTables(ITexts texts)
{
    private const double TargetWeight = 3;
    private const double NarrowWeight = 1.2;
    private const double BadgeWeight = 1.4;
    private const double NoteWeight = 2.6;
    private const string RestorePrefix = "Restorability_";
    private const string Removed = "Outcome_Removed";
    private const string Skipped = "Outcome_Skipped";
    private const string Failed = "Outcome_Failed";

    private readonly EntryTexts _entry = new(texts);

    public Table Confirm(IEnumerable<AssessedEntry> selection) =>
        new(
            Columns(CommonKeys.Finding, CommonKeys.Restore),
            [.. selection.Select(assessed => Row(
                assessed.Entry.Id,
                _entry.Badge(assessed),
                texts.Find(RestorePrefix + assessed.Entry.Id.Type.Restorability())))]);

    public Table Result(IEnumerable<CleanupOutcome> outcomes, bool hasBackup) =>
        new(
            Columns(CommonKeys.Result, CommonKeys.Note),
            [.. outcomes.Select(outcome => Row(outcome.Entry, State(outcome), NoteFor(outcome, hasBackup)))]);

    private IList<TableColumn> Columns(string badgeKey, string noteKey) =>
    [
        new(texts.Find(CommonKeys.Target), TargetWeight),
        new(texts.Find(CommonKeys.Type), NarrowWeight),
        new(texts.Find(badgeKey), BadgeWeight),
        new(texts.Find(noteKey), NoteWeight),
    ];

    private TableRow Row(CredentialId id, (BadgeKind Kind, string Label) badge, string note) =>
        new()
        {
            Id = id,
            Cells =
            [
                _entry.TargetCell(id, TargetWeight),
                new(NarrowWeight) { Text = _entry.TypeName(id.Type) },
                new(BadgeWeight) { Badge = badge.Kind, Text = badge.Label },
                new(NoteWeight) { Text = note },
            ],
        };

    private (BadgeKind Kind, string Label) State(CleanupOutcome outcome) =>
        outcome.Error is null ? (BadgeKind.Clean, texts.Find(Removed))
        : outcome.IsSkipped ? (BadgeKind.Outdated, texts.Find(Skipped))
        : (BadgeKind.Unreachable, texts.Find(Failed));

    private string NoteFor(CleanupOutcome outcome, bool hasBackup) =>
        outcome.Error is { } error
            ? _entry.ErrorText(error)
            : texts.Find(RestorePrefix + (hasBackup ? outcome.Entry.Type.Restorability() : Restorability.Impossible));
}
