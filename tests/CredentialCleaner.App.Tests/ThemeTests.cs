namespace CredentialCleaner.App.Tests;

public sealed class ThemeTests
{
    private const double MinimumContrast = 4.5;
    private const string ReferenceTheme = "Fjord";

    private static readonly string[] ExpectedThemes = ["Fjord", "Graphit", "Sand"];

    /// <summary>Text und Hintergrund, die in der Oberfläche aufeinandertreffen.</summary>
    private static readonly (string Text, string Background)[] TextOnBackground =
    [
        ("TextBrush", "PageBackgroundBrush"),
        ("TextBrush", "SurfaceBrush"),
        ("TextBrush", "SelectedRowBrush"),
        ("TextBrush", "SubtleSurfaceBrush"),
        ("MutedTextBrush", "SubtleSurfaceBrush"),
        ("NavSelectedForegroundBrush", "NavSelectedBackgroundBrush"),
        ("MutedTextBrush", "PageBackgroundBrush"),
        ("MutedTextBrush", "SurfaceBrush"),
        ("MutedTextBrush", "SelectedRowBrush"),
        ("AccentBrush", "PageBackgroundBrush"),
        ("AccentBrush", "SurfaceBrush"),
        ("AccentTextBrush", "AccentBrush"),
        ("FindingOutdatedForegroundBrush", "FindingOutdatedBackgroundBrush"),
        ("FindingUnreachableForegroundBrush", "FindingUnreachableBackgroundBrush"),
        ("FindingDuplicateForegroundBrush", "FindingDuplicateBackgroundBrush"),
        ("FindingOrphanedForegroundBrush", "FindingOrphanedBackgroundBrush"),
        ("StatusProtectedForegroundBrush", "StatusProtectedBackgroundBrush"),
        ("StatusCleanForegroundBrush", "StatusCleanBackgroundBrush"),
    ];

    public static TheoryData<string> Themes => [.. ExpectedThemes];

    public static MatrixTheoryData<string, (string Text, string Background)> Pairs =>
        new(ExpectedThemes, TextOnBackground);

    [Fact]
    public void All_three_themes_exist() =>
        Assert.Equal(ExpectedThemes.Order(), AppSources.FindThemes().Order());

    [Theory]
    [MemberData(nameof(Themes))]
    public void Theme_defines_every_key(string theme) =>
        Assert.Equal(
            AppSources.ReadTheme(ReferenceTheme).Keys.Order(),
            AppSources.ReadTheme(theme).Keys.Order());

    [Theory]
    [MemberData(nameof(Pairs))]
    public void Text_is_readable_on_its_background(string theme, (string Text, string Background) pair)
    {
        var brushes = AppSources.ReadTheme(theme);

        var contrast = Contrast.Between(brushes[pair.Text], brushes[pair.Background]);

        Assert.InRange(contrast, MinimumContrast, double.MaxValue);
    }
}
