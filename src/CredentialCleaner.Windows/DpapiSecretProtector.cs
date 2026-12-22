using System.Security.Cryptography;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Security.Cryptography;

namespace CredentialCleaner.Windows;

/// <summary>Verschlüsselt mit DPAPI, gebunden an das angemeldete Windows-Konto.</summary>
public sealed class DpapiSecretProtector : ISecretProtector
{
    public unsafe Result<byte[]> Protect(byte[] plain)
    {
        ArgumentNullException.ThrowIfNull(plain);
        CRYPT_INTEGER_BLOB output;
        fixed (byte* start = plain)
        {
            var input = new CRYPT_INTEGER_BLOB { pbData = start, cbData = (uint)plain.Length };
            return PInvoke.CryptProtectData(
                &input, default, null, null, null, PInvoke.CRYPTPROTECT_UI_FORBIDDEN, &output)
                ? Result.Success(Take(output))
                : Result.Failure<byte[]>(ErrorCode.ProtectionFailed);
        }
    }

    public unsafe Result<byte[]> Unprotect(byte[] encrypted)
    {
        ArgumentNullException.ThrowIfNull(encrypted);
        CRYPT_INTEGER_BLOB output;
        fixed (byte* start = encrypted)
        {
            var input = new CRYPT_INTEGER_BLOB { pbData = start, cbData = (uint)encrypted.Length };
            return PInvoke.CryptUnprotectData(
                &input, null, null, null, null, PInvoke.CRYPTPROTECT_UI_FORBIDDEN, &output)
                ? Result.Success(Take(output))
                : Result.Failure<byte[]>(ErrorCode.ProtectionFailed);
        }
    }

    /// <summary>Kopiert das Ergebnis, überschreibt den Speicher von Windows und gibt ihn frei.</summary>
    private static unsafe byte[] Take(CRYPT_INTEGER_BLOB blob)
    {
        var native = new Span<byte>(blob.pbData, checked((int)blob.cbData));
        var copy = native.ToArray();
        CryptographicOperations.ZeroMemory(native);
        PInvoke.LocalFree((HLOCAL)blob.pbData);
        return copy;
    }
}
