using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.UI.Text;

namespace CredentialCleaner.App.Controls;

/// <summary>Die gemeinsame Tabelle aller Seiten.</summary>
public sealed partial class CredentialList : UserControl
{
    public static readonly DependencyProperty TableProperty = DependencyProperty.Register(
        nameof(Table), typeof(Table), typeof(CredentialList), new PropertyMetadata(Table.Empty, OnTableChanged));

    public CredentialList() => InitializeComponent();

    public Table Table
    {
        get => (Table)GetValue(TableProperty);
        set => SetValue(TableProperty, value);
    }

    public static FontWeight Weigh(bool strong) => strong ? FontWeights.SemiBold : FontWeights.Normal;

    private static void OnTableChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        var list = (CredentialList)sender;
        var table = (Table)args.NewValue;
        list.HeaderRow.ItemsSource = table.Columns;
        list.Rows.ItemsSource = table.Rows;
    }
}
