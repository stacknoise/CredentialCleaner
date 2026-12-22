using Microsoft.UI.Xaml;
using Microsoft.Windows.ApplicationModel.Resources;

namespace CredentialCleaner.App;

/// <summary>Hauptfenster, bis Etappe 5 nur ein Platzhalter.</summary>
public sealed partial class MainWindow : Window
{
    private const string TitleKey = "AppTitle";

    public MainWindow()
    {
        InitializeComponent();

        // Window unterstützt kein x:Uid, der Titel kommt deshalb im Code aus den Ressourcen.
        Title = new ResourceLoader().GetString(TitleKey);
    }
}
