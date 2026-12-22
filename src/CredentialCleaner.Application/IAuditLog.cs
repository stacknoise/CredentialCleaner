using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Protokoll der Änderungen.</summary>
public interface IAuditLog
{
    public Result<ImmutableArray<AuditEntry>> Read();

    public Result<AuditEntry> Append(AuditEntry entry);

    /// <summary>Entfernt Zeilen, die älter sind, und nennt ihre Zahl.</summary>
    public Result<int> RemoveOlderThan(DateTimeOffset limit);
}
