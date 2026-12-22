namespace CredentialCleaner.Domain;

/// <summary>Ein vollständiger Eintrag samt Geheimnissen, nur für Sicherung und Wiederherstellung.</summary>
public sealed record StoredCredential(CredentialEntry Entry, CredentialSecrets Secrets);
