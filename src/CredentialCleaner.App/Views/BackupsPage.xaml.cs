using CredentialCleaner.App.Controls;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CredentialCleaner.App.Views;

/// <summary>Sicherungen ansehen, wiederherstellen und löschen.</summary>
public sealed partial class BackupsPage : Page
{
    public BackupsPage() => InitializeComponent();

    internal BackupsViewModel ViewModel { get; private set; } = null!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        var context = (PageContext)e.Parameter;
        ViewModel = context.Root.CreateBackups();
        Bindings.Update();
        _ = ViewModel.LoadAsync();
    }

    private async void OnRestore(object sender, RoutedEventArgs e)
    {
        var choices = ViewModel.Prepare();
        if (choices.NeedsDialog)
        {
            var dialog = new RestoreDialog(choices) { XamlRoot = XamlRoot, RequestedTheme = ActualTheme };
            if (await dialog.ShowAsync() is not ContentDialogResult.Primary)
            {
                return;
            }
        }

        await ViewModel.RestoreAsync(choices);
    }

    private async void OnDelete(object sender, RoutedEventArgs e)
    {
        var dialog = new DeleteBackupDialog { XamlRoot = XamlRoot, RequestedTheme = ActualTheme };
        if (await dialog.ShowAsync() is ContentDialogResult.Primary)
        {
            await ViewModel.DeleteAsync();
        }
    }
}
