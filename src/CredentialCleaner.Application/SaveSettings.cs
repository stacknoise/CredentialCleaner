using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

public sealed class SaveSettings(ISettingsRepository settings)
{
    public Task<Result<CleanerSettings>> ExecuteAsync(CleanerSettings value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(value);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(settings.Save(value));
    }
}
