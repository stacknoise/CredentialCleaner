using System.Collections.Immutable;
using System.Text;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Antwort des Benutzers, wenn ein Eintrag schon existiert.</summary>
public enum ConflictDecision
{
    Keep,
    Replace,
}

public enum RestoreStatus
{
    Restored,
    RestoredWithoutPassword,
    NeedsDecision,
    Kept,
    Failed,
}

/// <summary>Ein Eintrag der Sicherung, der zurück soll.</summary>
/// <param name="Entry">Kennung in der Sicherung.</param>
/// <param name="Decision">Antwort bei einem Konflikt. Ohne Antwort wird nichts überschrieben.</param>
/// <param name="Password">Neu eingegebenes Kennwort, falls die Sicherung keines enthalten kann.</param>
public sealed record RestoreItem(CredentialId Entry, ConflictDecision? Decision = null, string? Password = null);

public sealed record RestoreRequest(Guid BackupId, ImmutableArray<RestoreItem> Items);

public sealed record RestoreOutcome(CredentialId Entry, RestoreStatus Status, ErrorCode? Error = null);

/// <summary>Stellt ausgewählte Einträge aus einer Sicherung wieder her.</summary>
public sealed class RestoreCredentials(
    ICredentialStore store,
    IBackupRepository backups,
    BackupSealer sealer,
    IAuditLog log)
{
    public Task<Result<ImmutableArray<RestoreOutcome>>> ExecuteAsync(
        RestoreRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(log.Read()
            .Then(_ => backups.Load(request.BackupId))
            .Then(backup => store.ReadAll().Map(current => request.Items
                .Select(item => Restore(item, backup, current))
                .ToImmutableArray())));
    }

    private RestoreOutcome Restore(RestoreItem item, Backup backup, ImmutableArray<CredentialEntry> current)
    {
        if (backup.Entries.FirstOrDefault(entry => entry.Id == item.Entry) is not { } saved)
        {
            return new RestoreOutcome(item.Entry, RestoreStatus.Failed, ErrorCode.NotFound);
        }

        var exists = current.Any(entry => CredentialIdentity.SameSlot(entry.Id, item.Entry));
        return exists && item.Decision is not ConflictDecision.Replace
            ? new RestoreOutcome(item.Entry, Unchanged(item.Decision))
            : sealer.Open(saved).Then(credential => Write(credential, item.Password)).Match(
                status => new RestoreOutcome(item.Entry, status),
                error => new RestoreOutcome(item.Entry, RestoreStatus.Failed, error));
    }

    private static RestoreStatus Unchanged(ConflictDecision? decision) =>
        decision is null ? RestoreStatus.NeedsDecision : RestoreStatus.Kept;

    private Result<RestoreStatus> Write(StoredCredential credential, string? password)
    {
        var complete = WithPassword(credential, password);
        try
        {
            return store.Write(complete).Map(_ => Describe(complete));
        }
        finally
        {
            complete.Secrets.Erase();
            credential.Secrets.Erase();
        }
    }

    /// <summary>Windows erwartet Kennwörter in UTF-16.</summary>
    private static StoredCredential WithPassword(StoredCredential credential, string? password) =>
        string.IsNullOrEmpty(password)
            ? credential
            : credential with { Secrets = credential.Secrets with { Password = Encoding.Unicode.GetBytes(password) } };

    private static RestoreStatus Describe(StoredCredential written) =>
        written.Entry.Id.Type.Restorability() is Restorability.WithoutPassword && written.Secrets.Password.Length == default
            ? RestoreStatus.RestoredWithoutPassword
            : RestoreStatus.Restored;
}
