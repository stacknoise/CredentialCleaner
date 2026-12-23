using CredentialCleaner.App.Composition;
using CredentialCleaner.App.ViewModels;
using CredentialCleaner.App.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CredentialCleaner.App.Controls;

/// <summary>Navigation und Benutzerkontext um alle Seiten.</summary>
public sealed partial class NavigationShell : UserControl, INavigator
{
    private static readonly Dictionary<PageId, Type> Views = new()
    {
        [PageId.Overview] = typeof(OverviewPage),
        [PageId.Entries] = typeof(EntriesPage),
        [PageId.Cleanup] = typeof(CleanupPage),
        [PageId.Backups] = typeof(BackupsPage),
        [PageId.AuditLog] = typeof(AuditLogPage),
        [PageId.Settings] = typeof(SettingsPage),
        [PageId.About] = typeof(AboutPage),
    };

    private readonly PageContext _context;

    internal NavigationShell(CompositionRoot root, IFileDialogs dialogs, IAppearance appearance)
    {
        InitializeComponent();
        _context = new PageContext(root, this, dialogs, appearance);
        UserName.Text = root.Platform.UserName;
        root.Session.Changed += (_, _) => ShowCount();
        Show(PageId.Overview);
    }

    public void Show(PageId page)
    {
        Menu.SelectedItem = Menu.MenuItems.Concat(Menu.FooterMenuItems).OfType<NavigationViewItem>()
            .FirstOrDefault(item => (string)item.Tag == page.ToString());
        Pages.Navigate(Views[page], _context);
    }

    private void ShowCount()
    {
        var report = _context.Root.Session.Report;
        EntryCount.Value = report?.Entries.Length ?? default;
        EntryCount.Visibility = report is null ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args) =>
        Show(Enum.Parse<PageId>((string)args.InvokedItemContainer.Tag));
}

/// <summary>Was jede Seite beim Öffnen bekommt.</summary>
internal sealed record PageContext(
    CompositionRoot Root,
    INavigator Navigator,
    IFileDialogs Dialogs,
    IAppearance Appearance);
