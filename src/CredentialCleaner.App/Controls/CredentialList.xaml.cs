using CredentialCleaner.App.Services;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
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
    private const string UnsortedLabel = "Table_Unsorted";
    private const string AnnouncedLabel = "Table_Sorted";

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
            Announce((UIElement)sender, column);
        }
    }

    /// <summary>Ein geänderter ItemStatus allein wird nicht vorgelesen.</summary>
    private static void Announce(UIElement header, TableColumn column)
    {
        var state = column.Direction is SortDirection.None ? Texts.Find(UnsortedLabel) : Describe(column.Direction);
        FrameworkElementAutomationPeer.FromElement(header)?.RaiseNotificationEvent(
            AutomationNotificationKind.ActionCompleted,
            AutomationNotificationProcessing.ImportantMostRecent,
            Texts.Format(AnnouncedLabel, column.Header, state),
            nameof(Announce));
    }

    private void OnGripLoaded(object sender, RoutedEventArgs e)
    {
        var grip = (ColumnGrip)sender;
        if (grip.DataContext is TableColumn column)
        {
            AutomationProperties.SetName(grip, Texts.Format(GripLabel, column.Header));
            grip.Move = pixels => Resize(column, pixels);
        }
    }

    private double Resize(TableColumn column, double pixels)
    {
        if (HeaderRow.ItemsPanelRoot is not { } header)
        {
            return default;
        }

        var free = ColumnPanel.FreeWidth(header.ActualWidth, Table.Columns.Count);
        var applied = TableView.Resize(Table, column, pixels, free);
        Remeasure(HeaderRow);
        Remeasure(Rows);
        return applied;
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
