using CredentialCleaner.App.Controls;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CredentialCleaner.App.Views;

/// <summary>Bereinigung bestätigen und ihr Ergebnis.</summary>
public sealed partial class CleanupPage : Page
{
    public CleanupPage() => InitializeComponent();

    internal CleanupViewModel ViewModel { get; private set; } = null!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        var context = (PageContext)e.Parameter;
        ViewModel = context.Root.CreateCleanup(context.Navigator);
        Bindings.Update();
    }

    private async void OnRemove(object sender, RoutedEventArgs e) => await ViewModel.RemoveAsync();
}
