using System.Collections.Immutable;

namespace CredentialCleaner.Application;

/// <summary>Löst Servernamen auf.</summary>
public interface IHostResolver
{
    /// <summary>Adressen des Namens, leer, falls er sich nicht auflösen lässt.</summary>
    public Task<ImmutableArray<string>> ResolveAsync(string host, CancellationToken cancellationToken);
}
