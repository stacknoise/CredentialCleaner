using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.Application.Scenario;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Application;

public sealed class RestoreCredentialsTests
{
    private const string Target = "files.example.test";
    private const string NewPassword = "typed-again";

    private static readonly byte[] Garbage = [1];

    private readonly CredentialEntry _entry = Entry(Target, lastWritten: Old);

    private static async Task<Guid> RemoveAsync(Scenario scenario, CredentialEntry entry) =>
        Value(await scenario.CleanAsync(createBackup: true, entry)).BackupId!.Value;

    [Fact]
    public async Task Deleted_entry_returns_with_its_password_and_original_date()
    {
        var scenario = new Scenario(_entry);
        var backup = await RemoveAsync(scenario, _entry);

        var outcome = Assert.Single(await scenario.RestoreAsync(backup, new RestoreItem(_entry.Id)));

        Assert.Equal(RestoreStatus.Restored, outcome.Status);
        Assert.Equal(Old, Assert.Single(scenario.Entries()).LastWritten);
        var exported = Value(scenario.Store.Export(_entry.Id));
        Assert.Equal(InMemoryCredentialStore.SecretsOf(_entry.Id).Password, exported.Secrets.Password);
        Assert.Equal(Old, exported.Entry.LastWritten);
        Assert.Equal(AuditAction.Restored, scenario.Log.Lines.Last().Action);
    }

    [Theory]
    [InlineData(null, RestoreStatus.NeedsDecision)]
    [InlineData(ConflictDecision.Keep, RestoreStatus.Kept)]
    [InlineData(ConflictDecision.Replace, RestoreStatus.Restored)]
    public async Task Existing_entry_is_only_replaced_on_request(ConflictDecision? decision, RestoreStatus expected)
    {
        var scenario = new Scenario(_entry);
        var backup = await RemoveAsync(scenario, _entry);
        var other = Entry(Target.ToUpperInvariant(), userName: OtherUser);
        Value(scenario.Inner.Write(new StoredCredential(other, InMemoryCredentialStore.SecretsOf(other.Id))));

        var outcome = Assert.Single(await scenario.RestoreAsync(backup, new RestoreItem(_entry.Id, decision)));

        Assert.Equal(expected, outcome.Status);
        var user = Assert.Single(scenario.Entries()).Id.UserName;
        Assert.Equal(expected is RestoreStatus.Restored ? User : OtherUser, user);
    }

    [Theory]
    [InlineData(null, RestoreStatus.Restored)]
    [InlineData(NewPassword, RestoreStatus.Restored)]
    public async Task Typed_password_replaces_the_saved_one(string? password, RestoreStatus expected)
    {
        var scenario = new Scenario(_entry);
        var backup = await RemoveAsync(scenario, _entry);

        var item = new RestoreItem(_entry.Id, Password: password);
        var outcome = Assert.Single(await scenario.RestoreAsync(backup, item));

        Assert.Equal(expected, outcome.Status);
        var saved = Value(scenario.Store.Export(_entry.Id));
        Assert.Equal(password ?? Target, System.Text.Encoding.Unicode.GetString(saved.Secrets.Password));
        Assert.Equal(password is null ? Old : Now, saved.Entry.LastWritten);
    }

    private static async Task<(Scenario Scenario, Guid Backup)> OccupiedAsync(CredentialEntry entry)
    {
        var scenario = new Scenario(entry);
        var backup = await RemoveAsync(scenario, entry);
        var other = Entry(Target, userName: OtherUser);
        Value(scenario.Inner.Write(new StoredCredential(other, InMemoryCredentialStore.SecretsOf(other.Id))));
        return (scenario, backup);
    }

    private static async Task<Result<RestoreReport>> ReplaceAsync(Scenario scenario, Guid backup, CredentialId id) =>
        await scenario.Restore.ExecuteAsync(
            new RestoreRequest(backup, [new RestoreItem(id, ConflictDecision.Replace)]),
            CancellationToken.None);

    [Fact]
    public async Task Replaced_entry_is_backed_up_first()
    {
        var (scenario, backup) = await OccupiedAsync(_entry);

        var report = Value(await ReplaceAsync(scenario, backup, _entry.Id));

        var saved = scenario.Backups.Saved[report.ReplacedBackupId!.Value];
        Assert.Equal(OtherUser, Assert.Single(saved.Entries).Id.UserName);
    }

    [Fact]
    public async Task Nothing_is_replaced_without_a_backup_of_it()
    {
        var (scenario, backup) = await OccupiedAsync(_entry);
        scenario.Backups.SaveError = ErrorCode.StorageFailed;

        var result = await ReplaceAsync(scenario, backup, _entry.Id);

        Assert.Equal(ErrorCode.StorageFailed, result.FindError());
        Assert.Equal(OtherUser, Assert.Single(scenario.Entries()).Id.UserName);
    }

    [Fact]
    public async Task Existing_password_is_not_replaced_by_an_empty_one()
    {
        var (scenario, entry, backup) = WithoutPassword();

        var outcome = Assert.Single(Value(await ReplaceAsync(scenario, backup, entry.Id)).Outcomes);

        Assert.Equal(RestoreStatus.NeedsPassword, outcome.Status);
        var kept = Value(scenario.Inner.Export(entry.Id)).Secrets.Password;
        Assert.Equal(InMemoryCredentialStore.SecretsOf(entry.Id).Password, kept);
    }

    [Fact]
    public async Task Damaged_log_and_dates_do_not_block_restoring()
    {
        var scenario = new Scenario(_entry);
        var backup = await RemoveAsync(scenario, _entry);
        scenario.Log.ReadError = ErrorCode.StorageFailed;
        scenario.Dates.ReadError = ErrorCode.StorageFailed;

        var outcome = Assert.Single(await scenario.RestoreAsync(backup, new RestoreItem(_entry.Id)));

        Assert.Equal(RestoreStatus.Restored, outcome.Status);
        Assert.Null(Assert.Single(scenario.Entries()).LastWritten);
    }

    /// <summary>Ein Windows-Kennworteintrag, dessen Sicherung kein Kennwort enthält.</summary>
    private static (Scenario Scenario, CredentialEntry Entry, Guid Backup) WithoutPassword()
    {
        var entry = Entry(Target, CredentialType.DomainPassword);
        var scenario = new Scenario(entry);
        var sealedEntry = Value(scenario.Sealer.Seal(new StoredCredential(entry, new CredentialSecrets())));
        var backup = new Backup(Guid.NewGuid(), Now, [sealedEntry]);
        Value(scenario.Backups.Save(backup));
        return (scenario, entry, backup.Id);
    }

    [Fact]
    public async Task Entry_missing_in_the_backup_is_reported()
    {
        var scenario = new Scenario(_entry);
        var backup = await RemoveAsync(scenario, _entry);

        var outcome = Assert.Single(await scenario.RestoreAsync(backup, new RestoreItem(Entry(NewPassword).Id)));

        Assert.Equal((RestoreStatus.Failed, ErrorCode.NotFound), (outcome.Status, outcome.Error));
    }

    [Fact]
    public async Task Unreadable_payload_fails_only_this_entry()
    {
        var scenario = new Scenario(_entry);
        var backup = await RemoveAsync(scenario, _entry);
        scenario.Backups.OnLoad = saved => saved with { Entries = [.. saved.Entries.Select(Damage)] };

        var outcome = Assert.Single(await scenario.RestoreAsync(backup, new RestoreItem(_entry.Id)));

        Assert.Equal((RestoreStatus.Failed, ErrorCode.BackupMismatch), (outcome.Status, outcome.Error));
        Assert.Empty(scenario.Entries());
    }

    private static BackupEntry Damage(BackupEntry entry) => entry with { Payload = Garbage };

    [Fact]
    public async Task Windows_password_entry_without_password_is_marked()
    {
        var (scenario, entry, backup) = WithoutPassword();
        Value(scenario.Inner.Delete(new Removal(entry.Id, [])));

        var outcome = Assert.Single(await scenario.RestoreAsync(backup, new RestoreItem(entry.Id)));

        Assert.Equal(RestoreStatus.RestoredWithoutPassword, outcome.Status);
    }
}
