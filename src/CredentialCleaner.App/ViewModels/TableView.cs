using System.Globalization;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Sortieren und Breiten ändern. Die Zeilen der Tabelle selbst behalten ihre Reihenfolge.</summary>
public static class TableView
{
    public const double MinimumColumnWidth = 40;

    private const int Neighbour = 1;
    private const CompareOptions Order = CompareOptions.IgnoreCase | CompareOptions.NumericOrdering;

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
    /// <returns>Die ausgeführte Verschiebung in Pixeln.</returns>
    public static double Resize(Table table, TableColumn column, double pixels, double freeWidth)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(column);
        if (!column.CanResize || freeWidth <= default(double))
        {
            return default;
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
        return moved / perPixel;
    }

    /// <summary>Zahlen im Text zählen nach ihrem Wert: 9 kommt vor 10.</summary>
    private static int Words(string left, string right) =>
        CultureInfo.CurrentCulture.CompareInfo.Compare(left, right, Order);

    private static int Compare(TableCell left, TableCell right)
    {
        if (left.SortKey is { } first && right.SortKey is { } second)
        {
            return first.CompareTo(second);
        }

        var text = Words(left.Text, right.Text);
        return text != default ? text : Words(left.Detail, right.Detail);
    }
}
