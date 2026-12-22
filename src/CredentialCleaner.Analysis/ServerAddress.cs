namespace CredentialCleaner.Analysis;

/// <summary>Server, auf den ein Ziel zeigt. Der Name ist vereinheitlicht.</summary>
/// <param name="Host">Servername in Kleinbuchstaben.</param>
/// <param name="Port">Port, wenn er vom Üblichen abweicht.</param>
/// <param name="Service">Wofür der Eintrag am Server gilt: Präfix, Protokoll, Pfad, Benutzerteil und Abfrage.</param>
public sealed record ServerAddress(string Host, int? Port, string Service = "");
