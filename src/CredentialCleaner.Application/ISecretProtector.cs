using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Verschlüsselt Geheimnisse für das angemeldete Konto.</summary>
public interface ISecretProtector
{
    public Result<byte[]> Protect(byte[] plain);

    public Result<byte[]> Unprotect(byte[] encrypted);
}
