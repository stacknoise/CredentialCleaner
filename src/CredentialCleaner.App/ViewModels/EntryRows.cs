using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Filter der Seite Einträge.</summary>
public enum EntryFilter
{
    All,
    Suggested,
    Outdated,
    Unreachable,
    Duplicate,
    Orphaned,
    Protected,
}

/// <summary>Baut die Tabelle der Einträge und prüft Filter und Suche.</summary>
public sealed class EntryRows(ITexts texts)
{
    private const double ChoiceWeight = 0.5;
    private const double TargetWeight = 3;
    private const double NarrowWeight = 1.2;
    private const double BadgeWeight = 1.4;
    private const double ReasonWeight = 2.4;
    private const string DatePattern = "Format_Date";

    private readonly EntryTexts _entry = new(texts);
    private readonly ReasonTexts _reason = new(texts);

    public IList<TableColumn> Columns =>
    [
        new(texts.Find(CommonKeys.Choice), ChoiceWeight),
        new(texts.Find(CommonKeys.TargetAndUser), TargetWeight),
        new(texts.Find(CommonKeys.Type), NarrowWeight),
        new(texts.Find(CommonKeys.Changed), NarrowWeight),
        new(texts.Find(CommonKeys.Finding), BadgeWeight),
        new(texts.Find(CommonKeys.Reason), ReasonWeight),
    ];

    public static bool Matches(AssessedEntry assessed, EntryFilter filter, string search)
    {
        ArgumentNullException.ThrowIfNull(assessed);
        var id = assessed.Entry.Id;
        var found = id.Target.Contains(search, StringComparison.CurrentCultureIgnoreCase)
            || id.UserName.Contains(search, StringComparison.CurrentCultureIgnoreCase);
        return found && filter switch
        {
            EntryFilter.All => true,
            EntryFilter.Suggested => assessed.IsPreselected,
            EntryFilter.Protected => assessed.IsProtected,
            _ => assessed.Findings.Any(finding => finding.Rule.ToString() == filter.ToString()),
        };
    }

    public TableRow Create(AssessedEntry assessed, IReadOnlySet<CredentialId> kept, bool selected)
    {
        ArgumentNullException.ThrowIfNull(assessed);
        var id = assessed.Entry.Id;
        var row = new TableRow
        {
            Id = id,
            CanSelect = !assessed.IsProtected,
            IsSelected = selected,
            Name = texts.Format(CommonKeys.SelectEntry, id.Target),
        };
        row.Cells = Cells(row, assessed, kept);
        return row;
    }

    private IList<TableCell> Cells(TableRow row, AssessedEntry assessed, IReadOnlySet<CredentialId> kept)
    {
        var badge = _entry.Badge(assessed);
        var written = assessed.Entry.LastWritten is { } date
            ? texts.Format(DatePattern, date.LocalDateTime)
            : texts.Find(CommonKeys.NoDate);
        return
        [
            EntryTexts.CheckCell(row, ChoiceWeight),
            _entry.TargetCell(assessed.Entry.Id, TargetWeight),
            new(NarrowWeight) { Text = _entry.TypeName(assessed.Entry.Id.Type) },
            new(NarrowWeight) { Text = written },
            new(BadgeWeight) { Badge = badge.Kind, Text = badge.Label },
            new(ReasonWeight) { Text = _reason.Explain(assessed, kept) },
        ];
    }
}
