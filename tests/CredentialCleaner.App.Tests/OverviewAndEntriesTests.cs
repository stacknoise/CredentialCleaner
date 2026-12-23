using CredentialCleaner.App.ViewModels;

namespace CredentialCleaner.App.Tests;

public sealed class OverviewAndEntriesTests
{
    private const int EntryCount = 3;
    private const string Search = "alpha";
    private const string Nonsense = "nothing matches this";

    [Fact]
    public async Task Overview_starts_with_a_welcome_and_shows_the_result_after_the_analysis()
    {
        using var harness = new Harness(Harness.Orphaned, Harness.OldServer, Harness.Vendor);
        var page = harness.Overview();
        await page.ActivateAsync();
        Assert.True(page.IsWelcome);

        await page.AnalyzeAsync();

        Assert.True(page.HasResult);
        Assert.True(page.HasSuggestions);
        Assert.Equal(EntryCount, page.Summary.Total);
        Assert.NotEmpty(page.Rules);
        Assert.NotEmpty(page.Subtitle);
        Assert.NotEmpty(page.ReviewLabel);
        Assert.NotEmpty(page.BackupNote);
        page.Deactivate();
    }

    [Fact]
    public async Task Overview_leads_to_the_entries_and_the_settings()
    {
        using var harness = await Harness.Analyzed();
        var page = harness.Overview();
        await page.ActivateAsync();

        page.Rules[default].Show();
        page.ReviewSuggestions();
        page.OpenSettings();

        Assert.Equal([PageId.Entries, PageId.Entries, PageId.Settings], harness.Navigator.Shown);
        Assert.NotNull(harness.Session.RequestedRule);
    }

    [Fact]
    public async Task Overview_reports_an_empty_store()
    {
        using var harness = new Harness();
        var page = harness.Overview();
        await page.ActivateAsync();

        await page.AnalyzeAsync();

        Assert.True(page.IsStoreEmpty);
        Assert.False(page.HasFailed);
        Assert.Empty(page.Failure);
    }

    [Fact]
    public void Entries_without_analysis_point_to_the_overview()
    {
        using var harness = new Harness(Harness.Orphaned);
        var page = harness.Entries();

        page.OpenOverview();

        Assert.True(page.IsNotAnalyzed);
        Assert.False(page.HasRows);
        Assert.Equal([PageId.Overview], harness.Navigator.Shown);
    }

    [Fact]
    public async Task Search_narrows_the_list_and_a_reset_brings_it_back()
    {
        using var harness = await Harness.Analyzed();
        var page = harness.Entries();

        page.Search = Search;
        Assert.Single(page.Table.Rows);
        page.Search = Nonsense;
        Assert.True(page.HasNoMatch);
        page.ResetFilter();

        Assert.Equal(EntryCount, page.Table.Rows.Count);
        Assert.NotEmpty(page.ShownLabel);
    }

    [Fact]
    public async Task Filters_and_selection_work_together()
    {
        using var harness = await Harness.Analyzed();
        var page = harness.Entries();

        page.Options[(int)EntryFilter.Protected].Pick();
        Assert.False(Assert.Single(page.Table.Rows).CanSelect);
        page.Options[(int)EntryFilter.All].Pick();
        page.ClearSelection();
        Assert.False(page.CanReview);
        page.SelectSuggestions();
        page.Review();

        Assert.True(page.CanReview);
        Assert.NotEmpty(page.SelectionLabel);
        Assert.Equal([PageId.Cleanup], harness.Navigator.Shown);
    }

    [Fact]
    public async Task A_row_is_read_out_with_its_content()
    {
        using var harness = await Harness.Analyzed();

        var row = harness.Entries().Table.Rows.Single(candidate => candidate.Id == Harness.OldServer.Id);

        Assert.Contains(Harness.OldServer.Id.Target, row.Spoken, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Ticking_a_row_adds_it_to_the_selection()
    {
        using var harness = await Harness.Analyzed();
        var page = harness.Entries();
        var row = page.Table.Rows.Single(candidate => candidate.Id == Harness.OldServer.Id);

        row.IsSelected = true;

        Assert.Contains(Harness.OldServer.Id, harness.Session.Selection);
    }
}
