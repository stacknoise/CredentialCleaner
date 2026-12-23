using System.Text;
using CredentialCleaner.App.ViewModels;
using CredentialCleaner.Domain;
using CredentialCleaner.Storage;

namespace CredentialCleaner.App.Tests;

public sealed class CleanupAndBackupTests
{
    private const string NewPassword = "fresh";
    private const string Secret = "S3cret-Value";
    private const string AllFiles = "*";

    [Fact]
    public void Nothing_selected_leads_back_to_the_entries()
    {
        using var harness = new Harness();
        var page = harness.Cleanup();

        page.BackToEntries();
        page.OpenBackups();
        page.OpenOverview();
        page.OpenAuditLog();

        Assert.True(page.IsEmpty);
        Assert.Equal([PageId.Entries, PageId.Backups, PageId.Overview, PageId.AuditLog], harness.Navigator.Shown);
    }

    [Fact]
    public async Task Removing_the_selection_shows_the_result()
    {
        using var harness = await Harness.Analyzed();
        harness.Session.Selection.Add(Harness.OldServer.Id);
        var page = harness.Cleanup();
        Assert.True(page.IsConfirming);
        Assert.True(page.Words.HasPartial);

        await page.RemoveAsync();

        Assert.True(page.IsDone);
        Assert.NotEmpty(page.Summary.Title);
        Assert.Empty(page.Failure);
        Assert.Empty(harness.Session.Selection);
    }

    [Fact]
    public async Task A_failed_backup_removes_nothing()
    {
        using var harness = await Harness.Analyzed();
        harness.Backups.SaveError = ErrorCode.StorageFailed;
        var page = harness.Cleanup();

        await page.RemoveAsync();

        Assert.True(page.IsAborted);
        Assert.NotEmpty(page.Failure);
        Assert.Empty(harness.Inner.Removed);
    }

    [Fact]
    public async Task Without_backup_the_page_warns()
    {
        using var harness = await Harness.Analyzed();
        var page = harness.Cleanup();

        page.CreateBackup = false;

        Assert.True(page.ShowNoBackupWarning);
        Assert.NotEmpty(page.Words.NoBackupWarning);
    }

    [Fact]
    public async Task A_removed_entry_comes_back_with_a_new_password()
    {
        using var harness = await Cleaned();
        var page = harness.BackupPage();
        await page.LoadAsync();
        page.Table.Rows.Single(row => row.Id == Harness.OldServer.Id).IsSelected = true;
        var choices = page.Prepare();
        Assert.True(choices.NeedsDialog);
        choices.Missing[default].Password = NewPassword;

        await page.RestoreAsync(choices);

        Assert.Empty(page.Failure);
        Assert.Contains(harness.Inner.ReadAll().Match(found => found, _ => []), e => e.Id == Harness.OldServer.Id);
    }

    [Fact]
    public async Task Replacing_without_password_is_blocked()
    {
        using var harness = await Cleaned();
        var page = harness.BackupPage();
        await page.LoadAsync();
        var existing = new RestoreViewModel(
            [new(Harness.OldServer.Id, Application.BackedUpState.Present)], Harness.Texts);

        existing.Existing[default].Replace = true;

        Assert.False(existing.CanRestore);
        Assert.NotEmpty(existing.BlockedReason);
        Assert.NotEmpty(existing.ExistingTitle);
        Assert.NotEmpty(existing.Existing[default].Detail);
        Assert.NotEmpty(existing.Existing[default].PasswordLabel);
    }

    [Fact]
    public async Task A_deleted_backup_disappears()
    {
        using var harness = await Cleaned();
        var page = harness.BackupPage();
        await page.LoadAsync();
        Assert.True(page.HasBackup);
        Assert.NotEmpty(page.Words.Title);
        Assert.NotEmpty(page.Words.Info);

        await page.DeleteAsync();

        Assert.True(page.IsEmpty);
        Assert.False(page.CanRestore);
    }

    [Fact]
    public async Task Neither_log_nor_backup_file_contains_a_password()
    {
        using var harness = new Harness(Harness.Orphaned);
        var secrets = new CredentialSecrets { Password = Encoding.Unicode.GetBytes(Secret) };
        harness.Inner.Write(new StoredCredential(Harness.Orphaned, secrets));
        await harness.Runner.StartAsync();

        await harness.Cleanup().RemoveAsync();

        var written = Stored(harness);
        Assert.Contains(Harness.Orphaned.Id.Target, written, StringComparison.Ordinal);
        Assert.DoesNotContain(Secret, written, StringComparison.Ordinal);
        Assert.DoesNotContain(
            Convert.ToBase64String(Encoding.Unicode.GetBytes(Secret)), written, StringComparison.Ordinal);
    }

    /// <summary>Schreibt Protokoll und Sicherung so auf die Platte, wie die App es tut.</summary>
    private static string Stored(Harness harness)
    {
        var log = new AuditLog(harness.Folder);
        harness.Log.Lines.ForEach(line => log.Append(line));
        new BackupRepository(harness.Folder).Save(Assert.Single(harness.Backups.Saved.Values));
        return string.Concat(Directory
            .EnumerateFiles(harness.Folder, AllFiles, SearchOption.AllDirectories)
            .Select(File.ReadAllText));
    }

    private static async Task<Harness> Cleaned()
    {
        var harness = await Harness.Analyzed();
        harness.Session.Selection.Add(Harness.OldServer.Id);
        await harness.Cleanup().RemoveAsync();
        return harness;
    }
}
