namespace CredentialCleaner.Domain;

/// <summary>Ein gespeicherter Eintrag ohne sein Kennwort.</summary>
public sealed record CredentialEntry
{
    private CredentialEntry(CredentialId id, DateTimeOffset? lastWritten)
    {
        Id = id;
        LastWritten = lastWritten;
    }

    public CredentialId Id { get; }

    /// <summary>Letzte Änderung. Fehlt bei Webanmeldeinformationen, Windows liefert dort kein Datum.</summary>
    public DateTimeOffset? LastWritten { get; }

    public static Result<CredentialEntry> Create(CredentialId id, DateTimeOffset? lastWritten)
    {
        ArgumentNullException.ThrowIfNull(id);
        return string.IsNullOrWhiteSpace(id.Target)
            ? Result.Failure<CredentialEntry>(ErrorCode.InvalidEntry)
            : Result.Success(new CredentialEntry(id, lastWritten));
    }
}
