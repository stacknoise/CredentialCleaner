using CredentialCleaner.App.Composition;
using CredentialCleaner.App.Controls;
using CredentialCleaner.App.Services;
using CredentialCleaner.App.ViewModels;
using CredentialCleaner.App.Views;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.ApplicationModel.Resources;

namespace CredentialCleaner.App;

/// <summary>Hauptfenster mit Navigation.</summary>
public sealed partial class MainWindow : Window
{
    private const string TitleKey = "AppTitle";
    private const int InitialWidth = 1360;
    private const int InitialHeight = 900;
    private const int Halves = 2;

    private readonly ThemeService _appearance;

    internal MainWindow(CompositionRoot root)
    {
        InitializeComponent();

        // Window unterstützt kein x:Uid, der Titel kommt deshalb im Code aus den Ressourcen.
        Title = new ResourceLoader().GetString(TitleKey);
        // Die Skalierung des Bildschirms steht erst fest, wenn der Inhalt geladen ist.
        Root.Loaded += FitIntoScreen;
        _appearance = new ThemeService(Root, AppWindow);
        _appearance.Apply(root.Session.Settings.Match(settings => settings.Theme, _ => default));
    }

    // Die Startgröße gilt bei 100 %. Auf kleinen Bildschirmen endet das Fenster an der Taskleiste.
    private void FitIntoScreen(object sender, RoutedEventArgs args)
    {
        Root.Loaded -= FitIntoScreen;
        var scale = Root.XamlRoot.RasterizationScale;
        var display = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Nearest);
        var area = display.WorkArea;
        var width = Math.Min((int)(InitialWidth * scale), area.Width);
        var height = Math.Min((int)(InitialHeight * scale), area.Height);
        AppWindow.MoveAndResize(
            new global::Windows.Graphics.RectInt32(
                area.X + ((area.Width - width) / Halves), area.Y + ((area.Height - height) / Halves), width, height),
            display);
    }

    /// <summary>Erst nach der Zustimmung: die Seiten lesen beim Öffnen den Anmeldespeicher.</summary>
    internal void ShowPages(CompositionRoot root) =>
        Root.Children.Add(new NavigationShell(root, new FileDialogs(this), _appearance));

    /// <summary>Fragt nur, solange nicht zugestimmt wurde. Falsch heißt: beenden.</summary>
    internal async Task<bool> ConfirmTermsAsync(TermsViewModel terms)
    {
        if (!terms.IsRequired)
        {
            return true;
        }

        await WaitUntilShownAsync();
        await terms.LoadAsync();
        var dialog = new TermsDialog(terms) { XamlRoot = Root.XamlRoot, RequestedTheme = Root.ActualTheme };
        if (await dialog.ShowAsync() is not ContentDialogResult.Primary)
        {
            return false;
        }

        await terms.AcceptAsync();
        return true;
    }

    private Task WaitUntilShownAsync()
    {
        if (Root.IsLoaded)
        {
            return Task.CompletedTask;
        }

        var shown = new TaskCompletionSource();
        Root.Loaded += (_, _) => shown.TrySetResult();
        return shown.Task;
    }
}
