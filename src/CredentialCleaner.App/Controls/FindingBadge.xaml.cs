using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace CredentialCleaner.App.Controls;

/// <summary>Einzige Stelle, die einem Befund seine Farbe gibt.</summary>
public sealed partial class FindingBadge : UserControl
{
    private const string ForegroundSuffix = "ForegroundBrush";
    private const string BackgroundSuffix = "BackgroundBrush";

    public static readonly DependencyProperty KindProperty = DependencyProperty.Register(
        nameof(Kind), typeof(BadgeKind), typeof(FindingBadge), new PropertyMetadata(BadgeKind.Neutral, OnChanged));

    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(FindingBadge), new PropertyMetadata(string.Empty, OnChanged));

    private static readonly Dictionary<BadgeKind, string> Prefixes = new()
    {
        [BadgeKind.Outdated] = "FindingOutdated",
        [BadgeKind.Unreachable] = "FindingUnreachable",
        [BadgeKind.Duplicate] = "FindingDuplicate",
        [BadgeKind.Orphaned] = "FindingOrphaned",
        [BadgeKind.Protected] = "StatusProtected",
        [BadgeKind.Clean] = "StatusClean",
        [BadgeKind.Neutral] = "StatusProtected",
    };

    public FindingBadge()
    {
        InitializeComponent();
        Paint();
    }

    public BadgeKind Kind
    {
        get => (BadgeKind)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    private static void OnChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        ((FindingBadge)sender).Paint();

    private void Paint()
    {
        var resources = Microsoft.UI.Xaml.Application.Current.Resources;
        Chip.Background = (Brush)resources[Prefixes[Kind] + BackgroundSuffix];
        Label.Foreground = (Brush)resources[Prefixes[Kind] + ForegroundSuffix];
        Label.Text = Text;
    }
}
