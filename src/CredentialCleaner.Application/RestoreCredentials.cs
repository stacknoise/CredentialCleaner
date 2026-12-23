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

    /// <summary>Die Sicherung enthält kein Kennwort, Ersetzen würde das vorhandene löschen.</summary>
    NeedsPassword,
    Failed,
}

/// <summary>Ein Eintrag der Sicherung, der zurück soll.</summary>
/// <param name="Entry">Kennung in der Sicherung.</param>
/// <param name="Decision">Antwort bei einem Konflikt. Ohne Antwort wird nichts überschrieben.</param>
/// <param name="Password">Neu eingegebenes Kennwort, falls die Sicherung keines enthalten kann.</param>
public sealed record RestoreItem(CredentialId Entry, ConflictDecision? Decision = null, string? Password = null);

public sealed record RestoreRequest(Guid BackupId, ImmutableArray<RestoreItem> Items);

public sealed record RestoreOutcome(CredentialId Entry, RestoreStatus Status, ErrorCode? Error = null);

/// <summary>Ergebnis je Eintrag. <paramref name="ReplacedBackupId"/> nennt die Sicherung der ersetzten Einträge.</summary>
public sealed record RestoreReport(Guid? ReplacedBackupId, ImmutableArray<RestoreOutcome> Outcomes);

/// <summary>Stellt ausgewählte Einträge aus einer Sicherung wieder her.</summary>
public sealed class RestoreCredentials(
    ICredentialStore store,
    IBackupRepository backups,
    BackupWriter backupWriter,
    BackupSealer sealer)
{
    public Task<Result<RestoreReport>> ExecuteAsync(RestoreRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(backups.Load(request.BackupId)
            .Then(backup => store.ReadAll().Then(current => Run(request, backup, current))));
    }

    /// <summary>Was ersetzt wird, wird vorher gesichert. Scheitert das, wird nichts geschrieben.</summary>
    private Result<RestoreReport> Run(RestoreRequest request, Backup backup, ImmutableArray<CredentialEntry> current)
    {
        var replaced = Replaced(request, backup, current);
        var safeguard = replaced.IsEmpty
            ? Result.Success(new SafeguardId(null))
            : backupWriter.Write(replaced, BackupReason.Replace).Map(id => new SafeguardId(id));
        return safeguard.Map(saved => new RestoreReport(
            saved.Value,
            [.. request.Items.Select(item => Restore(item, backup, current))]));
    }

    private static ImmutableArray<CredentialId> Replaced(
        RestoreRequest request,
        Backup backup,
        ImmutableArray<CredentialEntry> current) =>
    [
        .. request.Items
            .Where(item => item.Decision is ConflictDecision.Replace)
            .Where(item => backup.Entries.Any(saved => saved.Id == item.Entry))
            .SelectMany(item => current.Where(entry => CredentialIdentity.SameSlot(entry.Id, item.Entry)))
            .Select(entry => entry.Id)
            .Distinct(),
    ];

    private RestoreOutcome Restore(RestoreItem item, Backup backup, ImmutableArray<CredentialEntry> current)
    {
        if (backup.Entries.FirstOrDefault(entry => entry.Id == item.Entry) is not { } saved)
        {
            return new RestoreOutcome(item.Entry, RestoreStatus.Failed, ErrorCode.NotFound);
        }

        var exists = current.Any(entry => CredentialIdentity.SameSlot(entry.Id, item.Entry));
        return exists && item.Decision is not ConflictDecision.Replace
            ? new RestoreOutcome(item.Entry, Unchanged(item.Decision))
            : sealer.Open(saved).Then(credential => Write(credential, item.Password, exists)).Match(
                status => new RestoreOutcome(item.Entry, status),
                error => new RestoreOutcome(item.Entry, RestoreStatus.Failed, error));
    }

    private static RestoreStatus Unchanged(ConflictDecision? decision) =>
        decision is null ? RestoreStatus.NeedsDecision : RestoreStatus.Kept;

    private Result<RestoreStatus> Write(StoredCredential credential, string? password, bool replaces)
    {
        var complete = WithPassword(credential, password);
        try
        {
            var lacksPassword = LacksPassword(complete);
            return replaces && lacksPassword
                ? Result.Success(RestoreStatus.NeedsPassword)
                : store.Write(complete).Map(_ =>
                    lacksPassword ? RestoreStatus.RestoredWithoutPassword : RestoreStatus.Restored);
        }
        finally
        {
            complete.Secrets.Erase();
            credential.Secrets.Erase();
        }
    }

    /// <summary>
    /// Windows erwartet Kennwörter in UTF-16. Ein neu eingegebenes Kennwort ist frisch, das alte Datum
    /// gilt dafür nicht.
    /// </summary>
    private static StoredCredential WithPassword(StoredCredential credential, string? password) =>
        string.IsNullOrEmpty(password)
            ? credential
            : new StoredCredential(
                CredentialEntry.Create(credential.Entry.Id, lastWritten: null)
                    .Match(undated => undated, _ => credential.Entry),
                credential.Secrets with { Password = Encoding.Unicode.GetBytes(password) });

    private static bool LacksPassword(StoredCredential credential) =>
        credential.Entry.Id.Type.Restorability() is Restorability.WithoutPassword
            && credential.Secrets.Password.Length == default;

    private sealed record SafeguardId(Guid? Value);
}
