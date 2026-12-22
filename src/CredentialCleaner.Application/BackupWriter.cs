using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Sichert Einträge und liest die Sicherung zur Kontrolle zurück.</summary>
public sealed class BackupWriter(
    ICredentialStore store,
    IBackupRepository backups,
    BackupSealer sealer,
    TimeProvider clock)
{
    public Result<Guid> Write(ImmutableArray<CredentialId> entries) =>
        entries.Select(Seal)
            .Combine()
            .Map(sealedEntries => new Backup(Guid.NewGuid(), clock.GetUtcNow(), sealedEntries))
            .Then(backup => backups.Save(backup).Then(backups.Load).Then(read => Verify(backup, read)));

    private Result<BackupEntry> Seal(CredentialId id) =>
        store.Export(id).Then(credential =>
        {
            try
            {
                return sealer.Seal(credential);
            }
            finally
            {
                credential.Secrets.Erase();
            }
        });

    /// <summary>Jeder Eintrag muss unverändert zurückkommen und sich entschlüsseln lassen.</summary>
    private Result<Guid> Verify(Backup written, Backup read) =>
        written.Entries.Length == read.Entries.Length
            && written.Entries.Zip(read.Entries).All(pair => Matches(pair.First, pair.Second))
                ? Result.Success(read.Id)
                : Result.Failure<Guid>(ErrorCode.BackupMismatch);

    private bool Matches(BackupEntry written, BackupEntry read) =>
        written.Id == read.Id
            && written.LastWritten == read.LastWritten
            && written.Payload.AsSpan().SequenceEqual(read.Payload)
            && sealer.Open(read).Match(
                credential =>
                {
                    credential.Secrets.Erase();
                    return true;
                },
                _ => false);
}
