using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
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

    private void OnScrolled(object? sender, ScrollViewerViewChangedEventArgs args) => ReportScroll();

    // Auch ohne Bildlauf: ein Text, der ganz hineinpasst, gibt „Zustimmen“ sofort frei.
    private void OnResized(object sender, SizeChangedEventArgs args) => ReportScroll();

    private void ReportScroll() =>
        ViewModel.ReportScroll(License.VerticalOffset, License.ViewportHeight, License.ExtentHeight);
}
