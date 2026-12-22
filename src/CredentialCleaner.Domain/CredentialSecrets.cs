using System.Collections.Immutable;
using System.Security.Cryptography;

namespace CredentialCleaner.Domain;

/// <summary>Alles, was neben der Kennung zum Zurückschreiben nötig ist. Wird nie angezeigt oder protokolliert.</summary>
public sealed record CredentialSecrets
{
    public byte[] Password { get; init; } = [];

    public string? Comment { get; init; }

    public string? Alias { get; init; }

    public uint Persistence { get; init; }

    public uint Flags { get; init; }

    public ImmutableArray<CredentialField> Attributes { get; init; } = [];

    /// <summary>Überschreibt alle Geheimnisse im Arbeitsspeicher.</summary>
    public void Erase()
    {
        CryptographicOperations.ZeroMemory(Password);
        foreach (var attribute in Attributes)
        {
            CryptographicOperations.ZeroMemory(attribute.Value);
        }
    }
}
