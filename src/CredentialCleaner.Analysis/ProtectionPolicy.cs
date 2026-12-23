using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Entscheidet, welche Einträge nie vorgeschlagen und nie gelöscht werden.</summary>
public static class ProtectionPolicy
{
    public static bool IsProtected(CredentialEntry entry, CleanerSettings settings, KnownTargets knownTargets)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(knownTargets);

        // Erweiterte Einträge lehnt Windows beim Zurückschreiben ab, sie wären verloren.
        return entry.Id.Type is CredentialType.DomainExtended
            || settings.ExcludedTargets.Any(pattern => TargetPattern.Matches(pattern, entry.Id.Target))
            || knownTargets.ProtectedPrefixes.Any(prefix =>
                entry.Id.Target.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }
}
