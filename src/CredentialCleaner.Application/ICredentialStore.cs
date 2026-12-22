using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Zugriff auf gespeicherte Einträge.</summary>
public interface ICredentialStore
{
    /// <summary>Liest alle Einträge, ohne Kennwörter herauszugeben.</summary>
    public Result<ImmutableArray<CredentialEntry>> ReadAll();
}
