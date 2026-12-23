using CredentialCleaner.App.Controls;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CredentialCleaner.App.Views;

/// <summary>Ergebnis der letzten Analyse.</summary>
public sealed partial class OverviewPage : Page
{
    public OverviewPage() => InitializeComponent();

    internal OverviewViewModel ViewModel { get; private set; } = null!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        var context = (PageContext)e.Parameter;
        ViewModel = context.Root.CreateOverview(context.Navigator);
        Bindings.Update();
        _ = ViewModel.ActivateAsync();
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e) => ViewModel.Deactivate();

    private async void OnAnalyze(object sender, RoutedEventArgs e) => await ViewModel.AnalyzeAsync();
}
