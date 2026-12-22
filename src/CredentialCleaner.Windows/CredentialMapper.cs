using CredentialCleaner.Domain;
using Windows.Win32.Security.Credentials;

namespace CredentialCleaner.Windows;

/// <summary>Übersetzt die Felder eines Windows-Eintrags in einen <see cref="CredentialEntry"/>.</summary>
internal static class CredentialMapper
{
    public static Result<CredentialEntry> Map(CRED_TYPE type, string? target, string? userName, long fileTime) =>
        CredentialTypes.ToKnown(type) is { } known
            ? CredentialEntry.Create(
                new CredentialId(known, target ?? string.Empty, userName ?? string.Empty),
                ToTimestamp(fileTime))
            : Result.Failure<CredentialEntry>(ErrorCode.InvalidEntry);

    private static DateTimeOffset? ToTimestamp(long fileTime) =>
        fileTime > default(long) && fileTime <= DateTimeOffset.MaxValue.ToFileTime()
            ? DateTimeOffset.FromFileTime(fileTime).ToUniversalTime()
            : null;
}
