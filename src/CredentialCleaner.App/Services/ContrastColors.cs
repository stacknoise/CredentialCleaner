using Windows.UI;
using Windows.UI.ViewManagement;

namespace CredentialCleaner.App.Services;

/// <summary>Im Kontrastdesign gelten nur die Farben von Windows.</summary>
internal static class ContrastColors
{
    private const string Foreground = "ForegroundBrush";
    private const string Text = "TextBrush";
    private const string Border = "BorderBrush";
    private const string Accent = "AccentBrush";
    private const string AccentText = "AccentTextBrush";
    private const string Selected = "NavSelectedBackgroundBrush";
    private const string SelectedText = "NavSelectedForegroundBrush";

    public static Dictionary<string, Color> From(UISettings system, IEnumerable<string> keys) =>
        keys.ToDictionary(key => key, key => system.UIElementColor(ElementFor(key)));

    private static UIElementType ElementFor(string key) =>
        key switch
        {
            Accent or Selected => UIElementType.Highlight,
            AccentText or SelectedText => UIElementType.HighlightText,
            _ when IsLine(key) || key.EndsWith(Text, StringComparison.Ordinal)
                || key.EndsWith(Foreground, StringComparison.Ordinal) => UIElementType.WindowText,
            _ => UIElementType.Window,
        };

    private static bool IsLine(string key) => key.EndsWith(Border, StringComparison.Ordinal);
}
