using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Alle Fakten, auf denen die Regeln rechnen.</summary>
public sealed record AnalysisContext(
    ImmutableArray<CredentialEntry> Entries,
    CleanerSettings Settings,
    KnownTargets KnownTargets,
    DateTimeOffset Now,
    ImmutableHashSet<string> UnresolvedHosts,
    ImmutableArray<string> InstalledPrograms)
{
    /// <summary>Adressen je aufgelöstem Servernamen.</summary>
    public ImmutableDictionary<string, ImmutableArray<string>> Addresses { get; init; } =
        ImmutableDictionary<string, ImmutableArray<string>>.Empty;
}
