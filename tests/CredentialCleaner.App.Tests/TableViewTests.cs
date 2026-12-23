using CredentialCleaner.App.ViewModels;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.Tests;

public sealed class TableViewTests
{
    private const double Weight = 1;
    private const int Last = 1;
    private const double Width = 200;
    private const double Step = 50;
    private const double Precision = 0.001;
    private const string Nine = "9 entries";
    private const string Ten = "10 entries";

    private static readonly string[] Unsorted = ["beta", "alpha", "gamma"];
    private static readonly string[] Falling = ["gamma", "beta", "alpha"];
    private static readonly string[] Rising = ["alpha", "beta", "gamma"];

    [Fact]
    public void Three_clicks_sort_down_then_up_then_restore_the_order()
    {
        var table = Create();
        var column = table.Columns[default];

        TableView.Toggle(table, column);
        Assert.Equal(Falling, Texts(table));

        TableView.Toggle(table, column);
        Assert.Equal(Rising, Texts(table));

        TableView.Toggle(table, column);
        Assert.Equal(Unsorted, Texts(table));
        Assert.Equal(SortDirection.None, column.Direction);
    }

    [Fact]
    public void Another_column_takes_over_and_uses_its_sort_key()
    {
        var table = Create();
        TableView.Toggle(table, table.Columns[default]);

        TableView.Toggle(table, table.Columns[Last]);

        Assert.Equal(SortDirection.None, table.Columns[default].Direction);
        Assert.Equal(Unsorted.Reverse(), Texts(table));
    }

    [Fact]
    public void Resizing_moves_width_between_neighbours_and_keeps_a_minimum()
    {
        var table = new Session(Result.Success(new CleanerSettings())).Arrange(TableKind.Entries, Create());
        var (left, right) = (table.Columns[default], table.Columns[Last]);

        TableView.Resize(table, left, Step, Width);
        Assert.True(left.Weight > right.Weight);
        Assert.Equal(Weight + Weight, left.Weight + right.Weight, Precision);

        TableView.Resize(table, left, Width, Width);
        Assert.Equal(TableView.MinimumColumnWidth, right.Weight / (Weight + Weight) * Width, Precision);
        Assert.Equal(right.Weight, table.Rows[default].Cells[Last].CurrentWeight);
    }

    [Fact]
    public void Numbers_in_a_text_sort_by_value_and_a_blocked_drag_moves_nothing()
    {
        var table = new Session(Result.Success(new CleanerSettings())).Arrange(
            TableKind.Entries,
            new Table(
                [new(Nine, Weight), new(Ten, Weight)],
                [.. new[] { Ten, Nine }.Select(text => new TableRow { Cells = [new(Weight) { Text = text }] })]));
        TableView.Toggle(table, table.Columns[default]);
        TableView.Toggle(table, table.Columns[default]);

        Assert.Equal([Nine, Ten], Texts(table));
        TableView.Resize(table, table.Columns[default], Width, Width);
        Assert.Equal(default, TableView.Resize(table, table.Columns[default], Step, Width));
    }

    [Fact]
    public void A_table_opened_again_keeps_widths_and_sorting()
    {
        var session = new Session(Result.Success(new CleanerSettings()));
        var first = session.Arrange(TableKind.Entries, Create());
        TableView.Toggle(first, first.Columns[default]);
        TableView.Resize(first, first.Columns[default], Step, Width);

        var again = session.Arrange(TableKind.Entries, Create());

        Assert.Same(first.Columns, again.Columns);
        Assert.Equal(Falling, Texts(again));
        Assert.Equal(first.Columns[default].Weight, again.Rows[default].Cells[default].CurrentWeight);
    }

    private static IEnumerable<string> Texts(Table table) =>
        TableView.Sorted(table).Select(row => row.Cells[default].Text);

    private static Table Create() =>
        new(
            [new(nameof(TableColumn.Header), Weight), new(nameof(TableColumn.Weight), Weight)],
            [.. Unsorted.Select((text, index) => new TableRow
            {
                Cells = [new(Weight) { Text = text }, new(Weight) { SortKey = index }],
            })]);
}
