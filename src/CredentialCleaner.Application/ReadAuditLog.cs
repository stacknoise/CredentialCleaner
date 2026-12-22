using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Nennt das Protokoll, das Neueste zuerst.</summary>
public sealed class ReadAuditLog(IAuditLog log)
{
    public Task<Result<ImmutableArray<AuditEntry>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(log.Read()
            .Map(entries => entries.OrderByDescending(entry => entry.Time).ToImmutableArray()));
    }
}
