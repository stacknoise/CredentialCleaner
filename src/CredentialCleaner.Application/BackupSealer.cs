using System.Security.Cryptography;
using System.Text.Json;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Verschlüsselt die Geheimnisse eines Eintrags für die Sicherung und öffnet sie wieder.</summary>
public sealed class BackupSealer(ISecretProtector protector)
{
    public Result<BackupEntry> Seal(StoredCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        var plain = JsonSerializer.SerializeToUtf8Bytes(credential.Secrets);
        try
        {
            return protector.Protect(plain).Map(payload =>
                new BackupEntry(credential.Entry.Id, credential.Entry.LastWritten, payload));
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plain);
        }
    }

    public Result<StoredCredential> Open(BackupEntry sealedEntry)
    {
        ArgumentNullException.ThrowIfNull(sealedEntry);
        return CredentialEntry.Create(sealedEntry.Id, sealedEntry.LastWritten)
            .Then(entry => protector.Unprotect(sealedEntry.Payload).Then(plain => Read(entry, plain)));
    }

    private static Result<StoredCredential> Read(CredentialEntry entry, byte[] plain)
    {
        try
        {
            return JsonSerializer.Deserialize<CredentialSecrets>(plain) is { } secrets
                ? Result.Success(new StoredCredential(entry, secrets))
                : Result.Failure<StoredCredential>(ErrorCode.BackupMismatch);
        }
        catch (JsonException)
        {
            return Result.Failure<StoredCredential>(ErrorCode.BackupMismatch);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plain);
        }
    }
}
