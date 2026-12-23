using System.Collections.Immutable;
using CredentialCleaner.App.ViewModels;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using CredentialCleaner.Storage;

namespace CredentialCleaner.App.Tests;

public sealed class LogSettingsAboutTests
{
    private const string ExportFile = "log.csv";
    private const string NewFolder = "moved";
    private const string Pattern = "git:*";
    private const int Choice = 2;
    private const string Version = "1.2.3";
    private const string Component = "Sample Component";
    private const string License = "MIT";

    [Fact]
    public async Task The_log_can_be_filtered_and_exported()
    {
        using var harness = await Harness.Analyzed();
        var page = harness.AuditPage();
        await page.LoadAsync();
        harness.Dialogs.ExportFile = Path.Combine(harness.Folder, ExportFile);

        page.Options[(int)AuditFilter.Analysis].Pick();
        await page.ExportAsync();

        Assert.Single(page.Table.Rows);
        Assert.True(page.HasLines);
        Assert.True(page.HasStatus);
        Assert.NotEmpty(page.Footer);
        Assert.True(File.Exists(harness.Dialogs.ExportFile));
    }

    [Fact]
    public async Task An_unreadable_log_is_reported()
    {
        using var harness = new Harness();
        harness.Log.ReadError = ErrorCode.StorageFailed;
        var page = harness.AuditPage();

        await page.LoadAsync();

        Assert.True(page.HasStatus);
        Assert.False(page.IsEmpty);
    }

    [Fact]
    public void Changed_settings_are_kept()
    {
        using var harness = new Harness();
        var page = harness.SettingsPage();

        page.MonthsIndex = Choice;
        page.DaysIndex = Choice;
        page.CheckReachability = false;
        page.FindDuplicates = false;
        page.FindOrphaned = false;
        page.PreselectBackup = false;

        var reloaded = harness.SettingsPage();
        Assert.Equal(Choice, reloaded.MonthsIndex);
        Assert.Equal(Choice, reloaded.DaysIndex);
        Assert.False(reloaded.CheckReachability || reloaded.FindDuplicates || reloaded.FindOrphaned);
        Assert.False(reloaded.PreselectBackup);
    }

    [Fact]
    public void A_chosen_theme_applies_at_once()
    {
        using var harness = new Harness();
        var page = harness.SettingsPage();

        page.Themes.Single(theme => theme.Choice == ThemeChoice.Sand).Pick();
        page.Themes.Single(theme => theme.Choice == ThemeChoice.Sand).Pick();

        Assert.Equal([ThemeChoice.Sand], harness.Appearance.Applied);
    }

    [Fact]
    public void Exclusions_can_be_added_and_removed()
    {
        using var harness = new Harness();
        var page = harness.SettingsPage();

        page.Draft = Pattern;
        page.AddExclusion();
        var line = Assert.Single(page.Exclusions);
        line.Remove();

        Assert.True(page.HasNoExclusions);
        Assert.Empty(page.Draft);
    }

    [Fact]
    public async Task The_data_folder_can_be_changed()
    {
        using var harness = new Harness();
        var page = harness.SettingsPage();
        harness.Dialogs.Folder = Path.Combine(harness.Folder, NewFolder);

        await page.ChangeFolderAsync();

        Assert.Empty(page.Failure);
        Assert.Equal(harness.Dialogs.Folder, page.FolderLocation);
    }

    [Fact]
    public async Task About_lists_and_searches_the_components()
    {
        var page = new AboutViewModel(new ListThirdPartyNotices(new OneNotice()), Harness.Texts, Version);
        await page.LoadAsync();

        Assert.Equal(Component, page.SelectedName);
        Assert.NotEmpty(page.Meta);
        Assert.NotEmpty(page.Text);
        Assert.Contains(Version, page.Version, StringComparison.Ordinal);
        page.Search = Pattern;

        Assert.True(page.HasNoMatch);
    }

    private sealed class OneNotice : INoticeCatalog
    {
        public Result<ImmutableArray<ThirdPartyNotice>> Load() =>
            Result.Success<ImmutableArray<ThirdPartyNotice>>(
                [new(Component, Version, License, Copyright: null, Url: null, License, NoticeText: null)]);
    }
}
