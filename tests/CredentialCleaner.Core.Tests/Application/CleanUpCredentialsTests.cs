using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.Application.Scenario;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Application;

public sealed class CleanUpCredentialsTests
{
    private const string First = "first.example.test";
    private const string Second = "second.example.test";
    private const string ProtectedTarget = "system/core";

    private readonly CredentialEntry _first = Entry(First, lastWritten: Old);
    private readonly CredentialEntry _second = Entry(Second, lastWritten: Old);

    [Fact]
    public async Task Backup_is_written_before_entries_are_deleted()
    {
        var scenario = new Scenario(_first, _second);

        var report = Value(await scenario.CleanAsync(createBackup: true, _first));

        var backup = Assert.Single(scenario.Backups.Saved.Values);
        Assert.Equal(backup.Id, report.BackupId);
        Assert.Equal(_first.Id, Assert.Single(backup.Entries).Id);
        Assert.Null(Assert.Single(report.Outcomes).Error);
        Assert.Equal(_second.Id, Assert.Single(scenario.Entries()).Id);
        Assert.Equal([AuditAction.BackedUp, AuditAction.Deleted], scenario.Log.Lines.Select(line => line.Action));
        Assert.Equal(new BackupSummary(report.Outcomes.Length, default, BackupReason.Cleanup), scenario.Log.Lines[default].Backup);
        Assert.Equal(RuleId.Duplicate, Assert.Single(scenario.Log.Lines.Last().Rules));
    }

    [Fact]
    public async Task Failed_backup_leaves_the_store_unchanged()
    {
        var scenario = new Scenario(_first);
        scenario.Backups.SaveError = ErrorCode.StorageFailed;

        var result = await scenario.CleanAsync(createBackup: true, _first);

        Assert.Equal(ErrorCode.StorageFailed, result.FindError());
        Assert.Single(scenario.Entries());
        Assert.Empty(scenario.Inner.Removed);
    }

    [Fact]
    public async Task Backup_that_reads_back_differently_stops_the_cleanup()
    {
        var scenario = new Scenario(_first);
        scenario.Backups.OnLoad = backup => backup with { Entries = [] };

        var result = await scenario.CleanAsync(createBackup: true, _first);

        Assert.Equal(ErrorCode.BackupMismatch, result.FindError());
        Assert.Empty(scenario.Inner.Removed);
    }

    [Fact]
    public async Task Backup_can_be_declined()
    {
        var scenario = new Scenario(_first);

        var report = Value(await scenario.CleanAsync(createBackup: false, _first));

        Assert.Null(report.BackupId);
        Assert.Empty(scenario.Backups.Saved);
        Assert.Empty(scenario.Entries());
    }

    [Fact]
    public async Task Protected_changed_and_missing_entries_are_skipped_and_logged()
    {
        var kept = Entry(ProtectedTarget);
        var changed = Entry(First, lastWritten: Recent);
        var missing = Entry(Second);
        var scenario = new Scenario(kept, _first);

        var report = Value(await scenario.CleanAsync(createBackup: true, kept, changed, missing));

        Assert.Equal(
            [ErrorCode.ProtectedEntry, ErrorCode.EntryChanged, ErrorCode.NotFound],
            report.Outcomes.Select(outcome => outcome.Error!.Value));
        Assert.Null(report.BackupId);
        Assert.Empty(scenario.Inner.Removed);
        Assert.All(scenario.Log.Lines, line => Assert.Equal(AuditAction.Skipped, line.Action));
    }

    [Fact]
    public async Task One_failed_deletion_does_not_stop_the_others()
    {
        var scenario = new Scenario(_first, _second);
        scenario.Inner.DeleteError = id => id == _first.Id ? ErrorCode.AccessDenied : null;

        var report = Value(await scenario.CleanAsync(createBackup: true, _first, _second));

        Assert.Equal([ErrorCode.AccessDenied, null], report.Outcomes.Select(outcome => outcome.Error));
        Assert.Equal(_first.Id, Assert.Single(scenario.Entries()).Id);
        Assert.Equal(
            [ErrorCode.AccessDenied, null],
            scenario.Log.Lines.Where(line => line.Action is AuditAction.Deleted).Select(line => line.Error));
    }

    [Fact]
    public async Task Unreadable_log_stops_the_cleanup()
    {
        var scenario = new Scenario(_first);
        scenario.Log.ReadError = ErrorCode.StorageFailed;

        var result = await scenario.CleanAsync(createBackup: true, _first);

        Assert.Equal(ErrorCode.StorageFailed, result.FindError());
        Assert.Empty(scenario.Inner.Removed);
    }
}
