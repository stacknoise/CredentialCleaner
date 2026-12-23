using Microsoft.UI.Xaml.Controls;

namespace CredentialCleaner.App.Views;

/// <summary>Nachfrage, bevor eine Sicherung gelöscht wird.</summary>
public sealed partial class DeleteBackupDialog : ContentDialog
{
    public DeleteBackupDialog() => InitializeComponent();
}
