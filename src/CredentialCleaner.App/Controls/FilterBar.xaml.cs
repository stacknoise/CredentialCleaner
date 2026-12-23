using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CredentialCleaner.App.Controls;

/// <summary>Filterknöpfe mit Anzahl.</summary>
public sealed partial class FilterBar : UserControl
{
    public static readonly DependencyProperty OptionsProperty = DependencyProperty.Register(
        nameof(Options),
        typeof(IList<FilterOption>),
        typeof(FilterBar),
        new PropertyMetadata(null, OnOptionsChanged));

    public FilterBar() => InitializeComponent();

    public IList<FilterOption> Options
    {
        get => (IList<FilterOption>)GetValue(OptionsProperty);
        set => SetValue(OptionsProperty, value);
    }

    private static void OnOptionsChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        ((FilterBar)sender).Buttons.ItemsSource = args.NewValue;
}
