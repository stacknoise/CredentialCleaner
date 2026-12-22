namespace CredentialCleaner.Application;

/// <summary>Löst Servernamen auf.</summary>
public interface IHostResolver
{
    public Task<bool> CanResolveAsync(string host, CancellationToken cancellationToken);
}
