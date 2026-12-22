namespace CredentialCleaner.Domain;

/// <summary>Art eines Eintrags in der Anmeldeinformationsverwaltung.</summary>
public enum CredentialType
{
    Generic,
    GenericCertificate,
    DomainPassword,
    DomainCertificate,
    DomainVisiblePassword,
    DomainExtended,
    Web,
}
