using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Inspect;

/// <summary>Das Werkzeug liest nur und schreibt deshalb auch kein Protokoll.</summary>
internal sealed class NoAuditLog : IAuditLog
{
    public Result<ImmutableArray<AuditEntry>> Read() => Result.Success(ImmutableArray<AuditEntry>.Empty);

    public Result<AuditEntry> Append(AuditEntry entry) => Result.Success(entry);

    public Result<int> RemoveOlderThan(DateTimeOffset limit) => Result.Success(default(int));
}
