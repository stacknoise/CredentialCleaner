using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Security.Credentials;

namespace CredentialCleaner.Windows;

/// <summary>Generische und Windows-Anmeldeinformationen des angemeldeten Benutzers.</summary>
public sealed class Win32CredentialStore : ICredentialStore
{
    public bool CanHold(CredentialType type) => CredentialTypes.ToNative(type) is not null;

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

    public unsafe Result<StoredCredential> Export(CredentialId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        if (CredentialTypes.ToNative(id.Type) is not { } type)
        {
            return Result.Failure<StoredCredential>(ErrorCode.InvalidEntry);
        }

        CREDENTIALW* credential;
        fixed (char* target = id.Target)
        {
            if (!PInvoke.CredRead(target, type, default, &credential))
            {
                return Result.Failure<StoredCredential>(NativeCall.ToErrorCode(NativeCall.LastError()));
            }
        }

        return Take(credential, id);
    }

    public unsafe Result<CredentialId> Write(StoredCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        if (CredentialTypes.ToNative(credential.Entry.Id.Type) is not { } type)
        {
            return Result.Failure<CredentialId>(ErrorCode.InvalidEntry);
        }

        using var memory = new NativeMemoryScope();
        var native = NativeCredential.Build(credential, type, memory);
        return NativeCall.Check(PInvoke.CredWrite(&native, default), credential.Entry.Id);
    }

    public unsafe Result<CredentialId> Delete(Removal removal)
    {
        ArgumentNullException.ThrowIfNull(removal);
        var id = removal.Entry;
        if (CredentialTypes.ToNative(id.Type) is not { } type)
        {
            return Result.Failure<CredentialId>(ErrorCode.InvalidEntry);
        }

        fixed (char* target = id.Target)
        {
            return NativeCall.Check(PInvoke.CredDelete(target, type, default), id);
        }
    }

    /// <summary>Ein leerer Speicher ist kein Fehler.</summary>
    private static Result<ImmutableArray<CredentialEntry>> Failed(WIN32_ERROR error) =>
        error is WIN32_ERROR.ERROR_NOT_FOUND
            ? Result.Success(ImmutableArray<CredentialEntry>.Empty)
            : Result.Failure<ImmutableArray<CredentialEntry>>(NativeCall.ToErrorCode(error));

    private static unsafe ImmutableArray<CredentialEntry> Read(CREDENTIALW** credentials, int count)
    {
        // Die Liste liefert Kennwörter mit. Erst alle überschreiben, damit bei einem Fehler nichts stehen bleibt.
        for (var index = default(int); index < count; index++)
        {
            NativeCredential.Erase(credentials[index]);
        }

        var entries = ImmutableArray.CreateBuilder<CredentialEntry>(count);
        for (var index = default(int); index < count; index++)
        {
            NativeCredential.ReadEntry(credentials[index]).Map(entry =>
            {
                entries.Add(entry);
                return true;
            });
        }

        return entries.ToImmutable();
    }

    /// <summary>Kopiert den Eintrag und gibt den Speicher von Windows überschrieben zurück.</summary>
    private static unsafe Result<StoredCredential> Take(CREDENTIALW* credential, CredentialId id)
    {
        try
        {
            return NativeCredential.ReadEntry(credential).Then(entry => entry.Id == id
                ? Result.Success(new StoredCredential(entry, NativeCredential.ReadSecrets(credential)))
                : Result.Failure<StoredCredential>(ErrorCode.NotFound));
        }
        finally
        {
            NativeCredential.Erase(credential);
            PInvoke.CredFree(credential);
        }
    }
}
