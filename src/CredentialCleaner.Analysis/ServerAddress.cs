namespace CredentialCleaner.Analysis;

/// <summary>Server, auf den ein Ziel zeigt. Der Name ist vereinheitlicht.</summary>
public sealed record ServerAddress(string Host, int? Port);
