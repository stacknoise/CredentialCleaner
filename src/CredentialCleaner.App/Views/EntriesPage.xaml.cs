using CredentialCleaner.App.Controls;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CredentialCleaner.App.Views;

/// <summary>Einträge prüfen und auswählen.</summary>
public sealed partial class EntriesPage : Page
{
    public EntriesPage() => InitializeComponent();

    internal EntriesViewModel ViewModel { get; private set; } = null!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        var context = (PageContext)e.Parameter;
        ViewModel = context.Root.CreateEntries(context.Navigator);
        Bindings.Update();
    }
}
