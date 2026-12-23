using CredentialCleaner.App.Services;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI.Text;

namespace CredentialCleaner.App.Controls;

/// <summary>Die gemeinsame Tabelle aller Seiten.</summary>
public sealed partial class CredentialList : UserControl
{
    private const string Descending = "\u25BC";
    private const string Ascending = "\u25B2";
    private const string DescendingLabel = "Table_Descending";
    private const string AscendingLabel = "Table_Ascending";
    private const string GripLabel = "Table_Grip";

    private static readonly ResourceTexts Texts = new();

    public static readonly DependencyProperty TableProperty = DependencyProperty.Register(
        nameof(Table), typeof(Table), typeof(CredentialList), new PropertyMetadata(Table.Empty, OnTableChanged));

    public CredentialList() => InitializeComponent();

    public Table Table
    {
        get => (Table)GetValue(TableProperty);
        set => SetValue(TableProperty, value);
    }

    public static FontWeight Weigh(bool strong) => strong ? FontWeights.SemiBold : FontWeights.Normal;

    public static Visibility Not(bool shown) => shown ? Visibility.Collapsed : Visibility.Visible;

    public static string Arrow(SortDirection direction) => direction switch
    {
        SortDirection.Descending => Descending,
        SortDirection.Ascending => Ascending,
        _ => string.Empty,
    };

    public static string Describe(SortDirection direction) => direction switch
    {
        SortDirection.Descending => Texts.Find(DescendingLabel),
        SortDirection.Ascending => Texts.Find(AscendingLabel),
        _ => string.Empty,
    };

    private void OnSort(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TableColumn column })
        {
            TableView.Toggle(Table, column);
            Rows.ItemsSource = TableView.Sorted(Table);
        }
    }

    private void OnGripLoaded(object sender, RoutedEventArgs e)
    {
        var grip = (ColumnGrip)sender;
        if (grip.DataContext is TableColumn column)
        {
            AutomationProperties.SetName(grip, Texts.Format(GripLabel, column.Header));
            grip.Moved -= OnGripMoved;
            grip.Moved += OnGripMoved;
        }
    }

    private void OnGripMoved(object? sender, double pixels)
    {
        if (sender is ColumnGrip { DataContext: TableColumn column } && HeaderRow.ItemsPanelRoot is { } header)
        {
            TableView.Resize(Table, column, pixels, ColumnPanel.FreeWidth(header.ActualWidth, Table.Columns.Count));
            Remeasure(HeaderRow);
            Remeasure(Rows);
        }
    }

    /// <summary>Nur die gerade gezeichneten Zeilen, alle anderen messen sich beim Erscheinen.</summary>
    private static void Remeasure(DependencyObject parent)
    {
        for (var index = default(int); index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            var child = VisualTreeHelper.GetChild(parent, index);
            (child as ColumnPanel)?.InvalidateMeasure();
            Remeasure(child);
        }
    }

    private static void OnTableChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        var list = (CredentialList)sender;
        var table = (Table)args.NewValue;
        if (!ReferenceEquals(list.HeaderRow.ItemsSource, table.Columns))
        {
            list.HeaderRow.ItemsSource = table.Columns;
        }

        list.Rows.ItemsSource = TableView.Sorted(table);
    }
}
