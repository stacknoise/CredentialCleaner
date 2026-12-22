using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

public sealed class ExportAuditLog(IAuditLog log, IAuditExporter exporter)
{
    public Task<Result<string>> ExecuteAsync(string path, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(log.Read().Then(entries => exporter.Export(entries, path)));
    }
}
