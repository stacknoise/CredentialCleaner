namespace CredentialCleaner.Domain;

/// <summary>Zusatzfeld eines Eintrags. Manche Programme legen darin Geheimnisse ab.</summary>
public sealed record CredentialField(string Keyword, uint Flags, byte[] Value);
