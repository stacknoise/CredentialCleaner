using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace CredentialCleaner.App.Views;

/// <summary>Fragt je Eintrag, was beim Wiederherstellen geschehen soll.</summary>
public sealed partial class RestoreDialog : ContentDialog
{
    internal RestoreDialog(RestoreViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
    }

    internal RestoreViewModel ViewModel { get; }
}
