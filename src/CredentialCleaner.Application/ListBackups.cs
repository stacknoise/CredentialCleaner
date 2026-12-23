using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Was mit einem gesicherten Eintrag inzwischen geschehen ist.</summary>
public enum BackedUpState
{
    Removed,
    Present,
    Restored,
}

/// <summary>Ein gesicherter Eintrag mit seinem heutigen Zustand.</summary>
public sealed record BackedUpEntry(CredentialId Id, BackedUpState State);

/// <summary>Eine Sicherung, wie die Oberfläche sie zeigt.</summary>
/// <param name="Id">Kennung der Sicherung.</param>
/// <param name="Created">Zeitpunkt der Sicherung.</param>
/// <param name="DeletedAfter">Ab wann sie automatisch gelöscht wird, sonst nie.</param>
/// <param name="Entries">Gesicherte Einträge.</param>
public sealed record BackupOverview(
    Guid Id,
    DateTimeOffset Created,
    DateTimeOffset? DeletedAfter,
    ImmutableArray<BackedUpEntry> Entries);

/// <summary>Alle Sicherungen, die neueste zuerst.</summary>
public sealed class ListBackups(IBackupRepository backups, ICredentialStore store, IAuditLog log)
{
    public Task<Result<ImmutableArray<BackupOverview>>> ExecuteAsync(
        CleanerSettings settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(backups.List()
            .Then(list => store.ReadAll()
                .Then(current => log.Read()
                    .Map(lines => Describe(list, current, lines, settings.RetentionDays)))));
    }

    private static ImmutableArray<BackupOverview> Describe(
        ImmutableArray<Backup> list,
        ImmutableArray<CredentialEntry> current,
        ImmutableArray<AuditEntry> lines,
        int retentionDays) =>
    [
        .. list.OrderByDescending(backup => backup.Created)
            .Select(backup => new BackupOverview(
                backup.Id,
                backup.Created,
                retentionDays > default(int) ? backup.Created.AddDays(retentionDays) : null,
                [.. backup.Entries.Select(entry => new BackedUpEntry(entry.Id, StateOf(entry, backup, current, lines)))])),
    ];

    private static BackedUpState StateOf(
        BackupEntry entry,
        Backup backup,
        ImmutableArray<CredentialEntry> current,
        ImmutableArray<AuditEntry> lines)
    {
        if (!current.Any(present => CredentialIdentity.SameSlot(present.Id, entry.Id)))
        {
            return BackedUpState.Removed;
        }

        var restored = lines.Any(line => line.Action is AuditAction.Restored && line.Error is null
            && line.Entry == entry.Id && line.Time >= backup.Created);
        return restored ? BackedUpState.Restored : BackedUpState.Present;
    }
}
