using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Wann Windows zwei Kennungen für denselben Eintrag hält.</summary>
public static class CredentialIdentity
{
    /// <summary>
    /// Die Anmeldeinformationsverwaltung unterscheidet nach Art und Ziel, der Benutzer zählt nicht.
    /// Nur der Web-Speicher führt je Ressource mehrere Benutzer.
    /// </summary>
    public static bool SameSlot(CredentialId first, CredentialId second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return first.Type == second.Type
            && string.Equals(first.Target, second.Target, StringComparison.OrdinalIgnoreCase)
            && (first.Type is not CredentialType.Web
                || string.Equals(first.UserName, second.UserName, StringComparison.Ordinal));
    }
}
