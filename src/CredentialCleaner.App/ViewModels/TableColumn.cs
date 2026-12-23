using CommunityToolkit.Mvvm.ComponentModel;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Sortierung einer Spalte, in der Reihenfolge der Klicks.</summary>
public enum SortDirection
{
    None,
    Descending,
    Ascending,
}

/// <summary>Spaltenkopf, Anteil an der Breite und Sortierung.</summary>
public sealed partial class TableColumn(string header, double weight) : ObservableObject
{
    public string Header { get; } = header;

    /// <summary>Ändert sich, wenn die Spalte gezogen wird.</summary>
    public double Weight { get; set; } = weight;

    public bool CanSort { get; init; } = true;

    /// <summary>Hinter der letzten Spalte gibt es nichts zu ziehen.</summary>
    public bool CanResize { get; set; }

    [ObservableProperty]
    public partial SortDirection Direction { get; set; }
}
