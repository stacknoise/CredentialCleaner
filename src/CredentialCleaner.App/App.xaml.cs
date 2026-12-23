using CredentialCleaner.App.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CredentialCleaner.App;

/// <summary>Startpunkt der Anwendung.</summary>
public sealed partial class App : Microsoft.UI.Xaml.Application
{
    private const string ErrorTitle = "Unexpected_Title";
    private const string ErrorClose = "Unexpected_Close";

    private MainWindow? _window;

    public App()
    {
        InitializeComponent();
        UnhandledException += OnUnhandled;
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        var root = new CompositionRoot();
        _window = new MainWindow(root);
        _window.Activate();
        if (!await _window.ConfirmTermsAsync(root.CreateTerms()))
        {
            Exit();
            return;
        }

        _window.ShowPages(root);
        await PurgeExpiredAsync(root);
    }

    /// <summary>Abgelaufene Sicherungen und Protokollzeilen. Ohne lesbare Einstellungen wird nichts gelöscht.</summary>
    private static async Task PurgeExpiredAsync(CompositionRoot root)
    {
        var purge = root.CreatePurge();
        await root.Session.Settings.Match(
            settings => root.Session.ExclusiveAsync(() => purge.ExecuteAsync(settings, CancellationToken.None)),
            _ => Task.FromResult(Domain.Result.Success(new Application.PurgeReport(default, default))));
    }

    /// <summary>Einzige Stelle, die unerwartete Fehler abfängt.</summary>
    private async void OnUnhandled(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        if (_window?.Content.XamlRoot is not { } xamlRoot)
        {
            return;
        }

        e.Handled = true;
        var texts = new Services.ResourceTexts();
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = texts.Find(ErrorTitle),
            Content = e.Message,
            CloseButtonText = texts.Find(ErrorClose),
        };
        await dialog.ShowAsync();
    }
}
