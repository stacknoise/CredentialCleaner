using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

public sealed class DeleteBackup(IBackupRepository backups)
{
    public Task<Result<Guid>> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(backups.Delete(id));
    }
}
