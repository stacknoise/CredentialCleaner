using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace CredentialCleaner.App.Views;

/// <summary>Ohne Zustimmung beendet sich die App.</summary>
public sealed partial class TermsDialog : ContentDialog
{
    internal TermsDialog(TermsViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
    }

    internal TermsViewModel ViewModel { get; }
}
