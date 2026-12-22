using System.Collections.Immutable;
using System.Security.Cryptography;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Security.Credentials;

namespace CredentialCleaner.Windows;

/// <summary>Liest generische und Windows-Anmeldeinformationen des angemeldeten Benutzers.</summary>
public sealed class Win32CredentialStore : ICredentialStore
{
    /// <summary>Breite einer Hälfte der zweigeteilten Änderungszeit.</summary>
    private const int BitsPerHalf = 32;

    public unsafe Result<ImmutableArray<CredentialEntry>> ReadAll()
    {
        uint count;
        CREDENTIALW** credentials;
        if (!PInvoke.CredEnumerate(default, default, &count, &credentials))
        {
            return Failed(NativeCall.LastError());
        }

        try
        {
            return Result.Success(Read(credentials, checked((int)count)));
        }
        finally
        {
            PInvoke.CredFree(credentials);
        }
    }

    /// <summary>Ein leerer Speicher ist kein Fehler.</summary>
    private static Result<ImmutableArray<CredentialEntry>> Failed(WIN32_ERROR error) =>
        error is WIN32_ERROR.ERROR_NOT_FOUND
            ? Result.Success(ImmutableArray<CredentialEntry>.Empty)
            : Result.Failure<ImmutableArray<CredentialEntry>>(NativeCall.ToErrorCode(error));

    private static unsafe ImmutableArray<CredentialEntry> Read(CREDENTIALW** credentials, int count)
    {
        var entries = ImmutableArray.CreateBuilder<CredentialEntry>(count);
        for (var index = default(int); index < count; index++)
        {
            var credential = credentials[index];
            Erase(credential);
            Map(credential).Match(
                entry =>
                {
                    entries.Add(entry);
                    return true;
                },
                _ => false);
        }

        return entries.ToImmutable();
    }

    /// <summary>Die Liste liefert Kennwörter mit. Sie werden sofort überschrieben, nie kopiert.</summary>
    private static unsafe void Erase(CREDENTIALW* credential) =>
        CryptographicOperations.ZeroMemory(
            new Span<byte>(credential->CredentialBlob, checked((int)credential->CredentialBlobSize)));

    private static unsafe Result<CredentialEntry> Map(CREDENTIALW* credential) =>
        CredentialMapper.Map(
            credential->Type,
            credential->TargetName.ToString(),
            credential->UserName.ToString(),
            ((long)credential->LastWritten.dwHighDateTime << BitsPerHalf)
                | (uint)credential->LastWritten.dwLowDateTime);
}
