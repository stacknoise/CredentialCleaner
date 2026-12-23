using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Application;

/// <summary>Speicher, Protokoll und Sicherungen verdrahtet wie in der App.</summary>
internal sealed class Scenario
{
    public Scenario(params CredentialEntry[] entries)
    {
        Inner = new InMemoryCredentialStore(entries);
        var clock = new FixedClock();
        Store = new AuditedCredentialStore(new DatePreservingCredentialStore(Inner, Dates), Log, clock);
        Sealer = new BackupSealer(new ReversingProtector());
        var writer = new BackupWriter(Store, Backups, Sealer, Log, clock);
        CleanUp = new CleanUpCredentials(Store, writer, Log, new FixedFacts(), clock);
        Restore = new RestoreCredentials(Store, Backups, writer, Sealer);
    }

    public InMemoryCredentialStore Inner { get; }

    public InMemoryBackups Backups { get; } = new();

    public InMemoryAuditLog Log { get; } = new();

    public InMemoryDates Dates { get; } = new();

    public ICredentialStore Store { get; }

    public BackupSealer Sealer { get; }

    public CleanUpCredentials CleanUp { get; }

    public RestoreCredentials Restore { get; }

    public static T Value<T>(Result<T> result)
        where T : notnull =>
        result.Match(value => value, error => throw new InvalidOperationException(error.ToString()));

    public static AssessedEntry Selected(CredentialEntry entry) =>
        new(entry, IsProtected: false, [new Finding(entry.Id, RuleId.Duplicate, IsPreselected: true)]);

    public async Task<Result<CleanupReport>> CleanAsync(bool createBackup, params CredentialEntry[] entries) =>
        await CleanUp.ExecuteAsync(
            new CleanupRequest([.. entries.Select(Selected)], new CleanerSettings(), createBackup),
            CancellationToken.None);

    public async Task<ImmutableArray<RestoreOutcome>> RestoreAsync(Guid backupId, params RestoreItem[] items) =>
        Value(await Restore.ExecuteAsync(new RestoreRequest(backupId, [.. items]), CancellationToken.None)).Outcomes;

    public ImmutableArray<CredentialEntry> Entries() => Value(Store.ReadAll());
}
