using CredentialCleaner.App.Controls;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CredentialCleaner.App.Views;

/// <summary>Jede Änderung wird sofort gespeichert.</summary>
public sealed partial class SettingsPage : Page
{
    public SettingsPage() => InitializeComponent();

    internal SettingsViewModel ViewModel { get; private set; } = null!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        var context = (PageContext)e.Parameter;
        ViewModel = context.Root.CreateSettings(context.Dialogs, context.Appearance);
        Bindings.Update();
    }

    private async void OnChangeFolder(object sender, RoutedEventArgs e) => await ViewModel.ChangeFolderAsync();
}
