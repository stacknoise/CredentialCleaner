using System.ComponentModel;
using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Security.Credentials;

namespace CredentialCleaner.Windows.StoreTests;

/// <summary>Verweis auf ein Zertifikat mit erfundenem Fingerabdruck, wie Windows ihn als Benutzer speichert.</summary>
internal static class CertificateReference
{
    public static unsafe string Invented()
    {
        var info = new CERT_CREDENTIAL_INFO { cbSize = (uint)sizeof(CERT_CREDENTIAL_INFO) };
        info.rgbHashOfCert[default] = byte.MaxValue;
        PWSTR marshaled;
        if (!PInvoke.CredMarshalCredential(CRED_MARSHAL_TYPE.CertCredential, &info, &marshaled))
        {
            throw new Win32Exception(Marshal.GetLastPInvokeError());
        }

        try
        {
            return marshaled.ToString();
        }
        finally
        {
            PInvoke.CredFree(marshaled.Value);
        }
    }
}
