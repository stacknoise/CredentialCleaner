using Microsoft.UI.Xaml;

namespace CredentialCleaner.App.Services;

/// <summary>Gibt den Steuerelementen von Windows dieselben Pinsel wie den eigenen Ansichten.</summary>
internal static class ControlBrushes
{
    private const string Accent = "AccentBrush";
    private const string OnAccent = "AccentTextBrush";
    private const string Surface = "SurfaceBrush";
    private const string Page = "PageBackgroundBrush";
    private const string Selected = "NavSelectedBackgroundBrush";
    private const string SelectedText = "NavSelectedForegroundBrush";

    private static readonly (string Control, string Own)[] Aliases =
    [
        ("AccentButtonBackground", Accent),
        ("AccentButtonBackgroundPointerOver", Accent),
        ("AccentButtonBackgroundPressed", Accent),
        ("AccentButtonForeground", OnAccent),
        ("AccentButtonForegroundPointerOver", OnAccent),
        ("AccentButtonForegroundPressed", OnAccent),
        ("CheckBoxCheckBackgroundFillChecked", Accent),
        ("CheckBoxCheckBackgroundFillCheckedPointerOver", Accent),
        ("CheckBoxCheckBackgroundStrokeChecked", Accent),
        ("CheckBoxCheckGlyphForegroundChecked", OnAccent),
        ("CheckBoxCheckGlyphForegroundCheckedPointerOver", OnAccent),
        ("RadioButtonOuterEllipseCheckedFill", Accent),
        ("RadioButtonOuterEllipseCheckedStroke", Accent),
        ("ToggleButtonBackgroundChecked", Accent),
        ("ToggleButtonBackgroundCheckedPointerOver", Accent),
        ("ToggleButtonForegroundChecked", OnAccent),
        ("ToggleButtonForegroundCheckedPointerOver", OnAccent),
        ("HyperlinkButtonForeground", Accent),
        ("InfoBadgeBackground", Accent),
        ("InfoBadgeForeground", OnAccent),
        ("ListViewItemSelectionIndicatorBrush", Accent),
        ("NavigationViewDefaultPaneBackground", Surface),
        ("NavigationViewExpandedPaneBackground", Surface),
        ("NavigationViewContentBackground", Page),
        ("NavigationViewItemBackgroundSelected", Selected),
        ("NavigationViewItemBackgroundSelectedPointerOver", Selected),
        ("NavigationViewItemForegroundSelected", SelectedText),
        ("NavigationViewItemForegroundSelectedPointerOver", SelectedText),
        ("NavigationViewSelectionIndicatorForeground", Accent),
    ];

    public static void Share(ResourceDictionary resources)
    {
        foreach (var (control, own) in Aliases)
        {
            resources[control] = resources[own];
        }
    }
}
