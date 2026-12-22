using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Zugriff auf gespeicherte Einträge.</summary>
public interface ICredentialStore
{
    /// <summary>Ob dieser Speicher Einträge dieser Art führt.</summary>
    public bool CanHold(CredentialType type);

    /// <summary>Liest alle Einträge, ohne Kennwörter herauszugeben.</summary>
    public Result<ImmutableArray<CredentialEntry>> ReadAll();

    /// <summary>Liest einen Eintrag samt Geheimnissen. Der Aufrufer löscht sie nach Gebrauch.</summary>
    public Result<StoredCredential> Export(CredentialId id);

    /// <summary>Legt den Eintrag an und überschreibt einen mit derselben Kennung.</summary>
    public Result<CredentialId> Write(StoredCredential credential);

    public Result<CredentialId> Delete(Removal removal);
}
