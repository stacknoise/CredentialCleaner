using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

public sealed class LoadSettings(ISettingsRepository settings)
{
    public Task<Result<CleanerSettings>> ExecuteAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(settings.Load());
    }
}
