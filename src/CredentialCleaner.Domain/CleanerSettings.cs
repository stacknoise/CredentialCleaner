using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Einstellbare Werte der Analyse.</summary>
public sealed record CleanerSettings
{
    public const int DefaultOutdatedAfterMonths = 12;

    public int OutdatedAfterMonths { get; init; } = DefaultOutdatedAfterMonths;

    public ImmutableHashSet<RuleId> DisabledRules { get; init; } = [];

    /// <summary>Eigene Ausnahmen: Ziele, die nie vorgeschlagen werden.</summary>
    public ImmutableHashSet<string> ExcludedTargets { get; init; } =
        ImmutableHashSet.Create<string>(StringComparer.OrdinalIgnoreCase);
}
