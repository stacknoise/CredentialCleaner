using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

public sealed record PurgeReport(int Backups, int AuditEntries);

/// <summary>Löscht Sicherungen und Protokolleinträge nach Ablauf der eingestellten Frist.</summary>
public sealed class PurgeExpired(IBackupRepository backups, IAuditLog log, TimeProvider clock)
{
    public Task<Result<PurgeReport>> ExecuteAsync(CleanerSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Purge(settings.RetentionDays));
    }

    /// <summary>Eine Frist ohne Tage löscht nichts, damit ein falscher Wert nicht alles entfernt.</summary>
    private Result<PurgeReport> Purge(int retentionDays)
    {
        if (retentionDays <= default(int))
        {
            return Result.Success(new PurgeReport(default, default));
        }

        var limit = clock.GetUtcNow().AddDays(-retentionDays);
        return DeleteBackups(limit)
            .Then(count => log.RemoveOlderThan(limit).Map(lines => new PurgeReport(count, lines)));
    }

    private Result<int> DeleteBackups(DateTimeOffset limit) =>
        backups.List()
            .Then(list => list.Where(backup => backup.Created < limit)
                .Select(backup => backups.Delete(backup.Id))
                .Combine())
            .Map(deleted => deleted.Length);
}
