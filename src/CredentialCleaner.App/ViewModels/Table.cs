using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Farbe eines Zustands, der Text steht daneben.</summary>
public enum BadgeKind
{
    Outdated,
    Unreachable,
    Duplicate,
    Orphaned,
    Protected,
    Clean,
    Neutral,
}

/// <summary>Womit jede Liste von Einträgen beginnt: Wahl, Ziel und Typ.</summary>
public static class LeadingColumns
{
    public const double ChoiceWeight = 0.5;
    public const double TargetWeight = 3;
    public const double NarrowWeight = 1.2;

    public static IList<TableColumn> Create(ITexts texts)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return
        [
            new(texts.Find(CommonKeys.Choice), ChoiceWeight) { CanSort = false },
            new(texts.Find(CommonKeys.TargetAndUser), TargetWeight),
            new(texts.Find(CommonKeys.Type), NarrowWeight),
        ];
    }
}

/// <summary>Eine Zelle: Text, zweite Zeile, Befund oder Auswahlkästchen.</summary>
public sealed record TableCell(double Weight)
{
    public string Text { get; init; } = string.Empty;

    public string Detail { get; init; } = string.Empty;

    public bool IsStrong { get; init; }

    /// <summary>Wonach sortiert wird, wenn der Text das nicht hergibt, etwa bei einem Datum.</summary>
    public long? SortKey { get; init; }

    /// <summary>Die Spalte der Zelle, sobald die Sitzung die Tabelle übernommen hat.</summary>
    public TableColumn? Column { get; init; }

    public double CurrentWeight => Column?.Weight ?? Weight;

    public BadgeKind? Badge { get; init; }

    public TableRow? Check { get; init; }

    public bool HasCheck => Check is not null;

    public bool HasText => Badge is null && Check is null;

    public bool HasDetail => Detail.Length > default(int);

    public bool HasBadge => Badge is not null;

    public BadgeKind BadgeColor => Badge ?? BadgeKind.Neutral;
}

/// <summary>Eine Zeile der gemeinsamen Tabelle.</summary>
public sealed partial class TableRow : ObservableObject
{
    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    public CredentialId? Id { get; init; }

    public bool CanSelect { get; init; }

    /// <summary>Name für Bildschirmleser.</summary>
    public string Name { get; init; } = string.Empty;

    public IList<TableCell> Cells { get; set; } = [];

    /// <summary>Die Zeile als Satz, sonst liest ein Vorleser den Klassennamen.</summary>
    public string Spoken => string.Join(
        SpokenSeparator,
        Cells.SelectMany(cell => new[] { cell.Text, cell.Detail }).Where(text => text.Length > default(int)));

    private const string SpokenSeparator = ", ";
}

/// <summary>Kopf und Zeilen einer Tabelle.</summary>
public sealed record Table(IList<TableColumn> Columns, IList<TableRow> Rows)
{
    public static Table Empty { get; } = new([], []);

    public bool IsEmpty => Rows.Count == default;
}
