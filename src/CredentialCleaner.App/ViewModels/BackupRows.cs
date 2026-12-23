using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Tabelle der Einträge einer Sicherung.</summary>
public sealed class BackupRows(ITexts texts)
{
    private const double ChoiceWeight = 0.5;
    private const double TargetWeight = 3;
    private const double NarrowWeight = 1.2;
    private const double ScopeWeight = 2.4;
    private const double BadgeWeight = 1.4;
    private const string ScopePrefix = "Scope_";
    private const string StatePrefix = "State_";
    private const string RestorePrefix = "RestoreStatus_";

    private readonly EntryTexts _entry = new(texts);

    public Table Create(BackupOverview backup, IReadOnlyDictionary<CredentialId, RestoreOutcome> outcomes)
    {
        ArgumentNullException.ThrowIfNull(backup);
        return new Table(
            [
                new(texts.Find(CommonKeys.Choice), ChoiceWeight),
                new(texts.Find(CommonKeys.TargetAndUser), TargetWeight),
                new(texts.Find(CommonKeys.Type), NarrowWeight),
                new(texts.Find(CommonKeys.Scope), ScopeWeight),
                new(texts.Find(CommonKeys.State), BadgeWeight),
            ],
            [.. backup.Entries.Select(entry => Row(entry, outcomes.GetValueOrDefault(entry.Id)))]);
    }

    private TableRow Row(BackedUpEntry entry, RestoreOutcome? outcome)
    {
        var row = new TableRow
        {
            Id = entry.Id,
            CanSelect = true,
            Name = texts.Format(CommonKeys.SelectEntry, entry.Id.Target),
        };
        row.Cells =
        [
            EntryTexts.CheckCell(row, ChoiceWeight),
            _entry.TargetCell(entry.Id, TargetWeight),
            new(NarrowWeight) { Text = _entry.TypeName(entry.Id.Type) },
            new(ScopeWeight) { Text = texts.Find(ScopePrefix + entry.Id.Type.Restorability()) },
            State(entry, outcome),
        ];
        return row;
    }

    /// <summary>Nach einem Versuch steht dessen Ausgang da, sonst der Zustand im Speicher.</summary>
    private TableCell State(BackedUpEntry entry, RestoreOutcome? outcome)
    {
        if (outcome is null)
        {
            return new TableCell(BadgeWeight)
            {
                Badge = entry.State is BackedUpState.Removed ? BadgeKind.Protected : BadgeKind.Clean,
                Text = texts.Find(StatePrefix + entry.State),
            };
        }

        var succeeded = outcome.Status is RestoreStatus.Restored or RestoreStatus.RestoredWithoutPassword;
        return new TableCell(BadgeWeight)
        {
            Badge = succeeded ? BadgeKind.Clean : BadgeKind.Unreachable,
            Text = outcome.Error is { } error ? _entry.ErrorText(error) : texts.Find(RestorePrefix + outcome.Status),
        };
    }
}
