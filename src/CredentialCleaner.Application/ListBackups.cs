using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Nennt die Sicherungen, die neueste zuerst.</summary>
public sealed class ListBackups(IBackupRepository backups)
{
    public Task<Result<ImmutableArray<Backup>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(backups.List()
            .Map(list => list.OrderByDescending(backup => backup.Created).ToImmutableArray()));
    }
}
