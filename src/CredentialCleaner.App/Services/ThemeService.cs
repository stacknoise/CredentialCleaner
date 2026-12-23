using CredentialCleaner.App.ViewModels;
using CredentialCleaner.Domain;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace CredentialCleaner.App.Services;

/// <summary>
/// Färbt die Pinsel der Ressourcen um. Alle Ansichten benutzen dieselben Pinsel und folgen damit sofort.
/// </summary>
internal sealed class ThemeService : IAppearance
{
    private static readonly System.Text.CompositeFormat ThemeSource =
        System.Text.CompositeFormat.Parse("ms-appx:///Themes/{0}.xaml");

    private readonly Dictionary<ThemeChoice, Dictionary<string, Color>> _themes = new ThemeChoice[]
        { ThemeChoice.Fjord, ThemeChoice.Graphit, ThemeChoice.Sand }
        .ToDictionary(theme => theme, Load);

    private readonly UISettings _system = new();
    private readonly AccessibilitySettings _accessibility = new();
    private readonly FrameworkElement _root;
    private readonly AppWindow _window;
    private ThemeChoice _choice;

    public ThemeService(FrameworkElement root, AppWindow window)
    {
        _root = root;
        _window = window;
        ControlBrushes.Share(Microsoft.UI.Xaml.Application.Current.Resources);

        // Wechsel von Windows-Modus oder Kontrastdesign kommen auf einem anderen Thread an.
        _system.ColorValuesChanged += (_, _) => _root.DispatcherQueue.TryEnqueue(() => Apply(_choice));
    }

    public void Apply(ThemeChoice choice)
    {
        _choice = choice;
        var theme = choice is ThemeChoice.System ? FollowWindows() : choice;
        var colors = _accessibility.HighContrast ? ContrastColors.From(_system, _themes[theme].Keys) : _themes[theme];
        foreach (var (key, color) in colors)
        {
            ((SolidColorBrush)Microsoft.UI.Xaml.Application.Current.Resources[key]).Color = color;
        }

        // Zweimal setzen: Windows-Steuerelemente lesen ihre Farben erst bei einem Wechsel neu.
        var wanted = theme is ThemeChoice.Graphit ? ElementTheme.Dark : ElementTheme.Light;
        _root.RequestedTheme = wanted is ElementTheme.Dark ? ElementTheme.Light : ElementTheme.Dark;
        _root.RequestedTheme = _accessibility.HighContrast ? ElementTheme.Default : wanted;

        AdjustContrast();
        PaintTitleBar(wanted);
    }

    // Die Pinsel tragen schon die Systemfarben, der zusätzliche Kasten hinter Texten stört nur.
    private void AdjustContrast() =>
        _root.HighContrastAdjustment = _accessibility.HighContrast
            ? ElementHighContrastAdjustment.None
            : ElementHighContrastAdjustment.Application;

    private void PaintTitleBar(ElementTheme wanted)
    {
        var themed = wanted is ElementTheme.Dark ? TitleBarTheme.Dark : TitleBarTheme.Light;
        _window.TitleBar.PreferredTheme = _accessibility.HighContrast ? TitleBarTheme.UseDefaultAppMode : themed;
    }

    private ThemeChoice FollowWindows() =>
        _system.GetColorValue(UIColorType.Background).R == default(byte) ? ThemeChoice.Graphit : ThemeChoice.Fjord;

    private static Dictionary<string, Color> Load(ThemeChoice theme)
    {
        var source = string.Format(System.Globalization.CultureInfo.InvariantCulture, ThemeSource, theme);
        var dictionary = new ResourceDictionary { Source = new Uri(source) };
        return dictionary.ToDictionary(pair => (string)pair.Key, pair => ((SolidColorBrush)pair.Value).Color);
    }
}
