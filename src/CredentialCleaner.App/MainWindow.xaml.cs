using CredentialCleaner.App.Composition;
using CredentialCleaner.App.Controls;
using CredentialCleaner.App.Services;
using Microsoft.UI.Xaml;
using Microsoft.Windows.ApplicationModel.Resources;

namespace CredentialCleaner.App;

/// <summary>Hauptfenster mit Navigation.</summary>
public sealed partial class MainWindow : Window
{
    private const string TitleKey = "AppTitle";
    private const int InitialWidth = 1360;
    private const int InitialHeight = 900;

    internal MainWindow(CompositionRoot root)
    {
        InitializeComponent();

        // Window unterstützt kein x:Uid, der Titel kommt deshalb im Code aus den Ressourcen.
        Title = new ResourceLoader().GetString(TitleKey);
        AppWindow.Resize(new global::Windows.Graphics.SizeInt32(InitialWidth, InitialHeight));
        var appearance = new ThemeService(Root, AppWindow);
        Root.Children.Add(new NavigationShell(root, new FileDialogs(this), appearance));
        appearance.Apply(root.Session.Settings.Match(settings => settings.Theme, _ => default));
    }
}
