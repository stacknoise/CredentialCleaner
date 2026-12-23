using CredentialCleaner.App.Controls;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CredentialCleaner.App.Views;

/// <summary>Version, Lizenz und Verwendungsnachweis.</summary>
public sealed partial class AboutPage : Page
{
    public AboutPage() => InitializeComponent();

    internal AboutViewModel ViewModel { get; private set; } = null!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        var context = (PageContext)e.Parameter;
        ViewModel = context.Root.CreateAbout();
        Bindings.Update();
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        await ViewModel.LoadAsync();
        Components.SelectedItem = ViewModel.Selected;
    }

    private void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        // Eine neue Suche leert die Liste kurz, der angezeigte Text bleibt dabei stehen.
        if (Components.SelectedItem is Domain.ThirdPartyNotice notice)
        {
            ViewModel.Selected = notice;
        }
    }
}
