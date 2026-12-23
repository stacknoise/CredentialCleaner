using CredentialCleaner.App.Controls;
using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CredentialCleaner.App.Views;

/// <summary>Alles, was die App getan hat.</summary>
public sealed partial class AuditLogPage : Page
{
    public AuditLogPage() => InitializeComponent();

    internal AuditLogViewModel ViewModel { get; private set; } = null!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        var context = (PageContext)e.Parameter;
        ViewModel = context.Root.CreateAuditLog(context.Dialogs);
        Bindings.Update();
        _ = ViewModel.LoadAsync();
    }

    private async void OnExport(object sender, RoutedEventArgs e) => await ViewModel.ExportAsync();
}
