namespace CredentialCleaner.App.ViewModels;

/// <summary>Sortieren und Breiten ändern. Die Zeilen der Tabelle selbst behalten ihre Reihenfolge.</summary>
public static class TableView
{
    public const double MinimumColumnWidth = 40;

    private const int Neighbour = 1;
    private const StringComparison Order = StringComparison.CurrentCultureIgnoreCase;

    /// <summary>Jeder Klick schaltet weiter: absteigend, aufsteigend, aus. Es zählt nur eine Spalte.</summary>
    public static void Toggle(Table table, TableColumn column)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(column);
        var next = column.Direction switch
        {
            SortDirection.None => SortDirection.Descending,
            SortDirection.Descending => SortDirection.Ascending,
            _ => SortDirection.None,
        };
        foreach (var other in table.Columns)
        {
            other.Direction = SortDirection.None;
        }

        column.Direction = column.CanSort ? next : SortDirection.None;
    }

    public static IList<TableRow> Sorted(Table table)
    {
        ArgumentNullException.ThrowIfNull(table);
        var column = table.Columns.FirstOrDefault(candidate => candidate.Direction is not SortDirection.None);
        if (column is null)
        {
            return table.Rows;
        }

        var index = table.Columns.IndexOf(column);
        var cells = Comparer<TableRow>.Create((left, right) => Compare(left.Cells[index], right.Cells[index]));
        return column.Direction is SortDirection.Ascending
            ? [.. table.Rows.Order(cells)]
            : [.. table.Rows.OrderDescending(cells)];
    }

    /// <summary>
    /// Verschiebt die Grenze hinter einer Spalte. Die Nachbarspalte gibt ab, was diese gewinnt,
    /// die Tabelle bleibt so breit wie vorher.
    /// </summary>
    public static void Resize(Table table, TableColumn column, double pixels, double freeWidth)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(column);
        if (!column.CanResize || freeWidth <= default(double))
        {
            return;
        }

        var next = table.Columns[table.Columns.IndexOf(column) + Neighbour];
        var perPixel = table.Columns.Sum(each => each.Weight) / freeWidth;
        var minimum = MinimumColumnWidth * perPixel;
        var moved = Math.Clamp(
            pixels * perPixel,
            Math.Min(default, minimum - column.Weight),
            Math.Max(default, next.Weight - minimum));
        column.Weight += moved;
        next.Weight -= moved;
    }

    private static int Compare(TableCell left, TableCell right)
    {
        if (left.SortKey is { } first && right.SortKey is { } second)
        {
            return first.CompareTo(second);
        }

        var text = string.Compare(left.Text, right.Text, Order);
        return text != default ? text : string.Compare(left.Detail, right.Detail, Order);
    }
}
