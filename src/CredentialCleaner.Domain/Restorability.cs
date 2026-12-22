namespace CredentialCleaner.Domain;

/// <summary>Was sich nach dem Löschen zurückholen lässt.</summary>
public enum Restorability
{
    Full,
    WithoutPassword,
    Impossible,
}

public static class CredentialTypeExtensions
{
    /// <summary>Windows gibt Kennwörter von Windows-Anmeldungen nicht heraus und lehnt erweiterte Einträge ab.</summary>
    public static Restorability Restorability(this CredentialType type) =>
        type switch
        {
            CredentialType.DomainPassword => Domain.Restorability.WithoutPassword,
            CredentialType.DomainExtended => Domain.Restorability.Impossible,
            _ => Domain.Restorability.Full,
        };
}
