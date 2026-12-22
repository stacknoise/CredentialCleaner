using Microsoft.UI.Xaml;

namespace CredentialCleaner.App;

/// <summary>Startpunkt der Anwendung.</summary>
public sealed partial class App : Microsoft.UI.Xaml.Application
{
    private MainWindow? _window;

    public App() => InitializeComponent();

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }
}
