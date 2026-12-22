using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Protokolliert jede Änderung, auch eine gescheiterte. Die Anwendungsfälle brauchen dafür keinen Code.</summary>
public sealed class AuditedCredentialStore(ICredentialStore inner, IAuditLog log, TimeProvider clock) : ICredentialStore
{
    public bool CanHold(CredentialType type) => inner.CanHold(type);

    public Result<ImmutableArray<CredentialEntry>> ReadAll() => inner.ReadAll();

    public Result<StoredCredential> Export(CredentialId id) => inner.Export(id);

    public Result<CredentialId> Write(StoredCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return Note(inner.Write(credential), AuditAction.Restored, credential.Entry.Id, []);
    }

    public Result<CredentialId> Delete(Removal removal)
    {
        ArgumentNullException.ThrowIfNull(removal);
        return Note(inner.Delete(removal), AuditAction.Deleted, removal.Entry, removal.Rules);
    }

    /// <summary>
    /// Ein Fehler beim Protokollieren macht die Änderung nicht rückgängig. Die Anwendungsfälle prüfen
    /// deshalb vor der ersten Änderung, dass das Protokoll lesbar ist.
    /// </summary>
    private Result<CredentialId> Note(
        Result<CredentialId> result,
        AuditAction action,
        CredentialId entry,
        ImmutableArray<RuleId> rules)
    {
        log.Append(new AuditEntry(clock.GetUtcNow(), action, entry, rules, result.FindError()));
        return result;
    }
}
