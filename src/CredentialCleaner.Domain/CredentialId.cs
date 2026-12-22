namespace CredentialCleaner.Domain;

/// <summary>Was einen Eintrag eindeutig macht. Bei Webanmeldeinformationen ist das Ziel die Ressource.</summary>
public sealed record CredentialId(CredentialType Type, string Target, string UserName);
