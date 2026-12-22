using CredentialCleaner.Domain;
using Windows.Win32.Security.Credentials;

namespace CredentialCleaner.Windows;

/// <summary>Zuordnung zwischen den Arten von Windows und denen der Domäne.</summary>
internal static class CredentialTypes
{
    private static readonly (CRED_TYPE Native, CredentialType Known)[] Pairs =
    [
        (CRED_TYPE.CRED_TYPE_GENERIC, CredentialType.Generic),
        (CRED_TYPE.CRED_TYPE_GENERIC_CERTIFICATE, CredentialType.GenericCertificate),
        (CRED_TYPE.CRED_TYPE_DOMAIN_PASSWORD, CredentialType.DomainPassword),
        (CRED_TYPE.CRED_TYPE_DOMAIN_CERTIFICATE, CredentialType.DomainCertificate),
        (CRED_TYPE.CRED_TYPE_DOMAIN_VISIBLE_PASSWORD, CredentialType.DomainVisiblePassword),
        (CRED_TYPE.CRED_TYPE_DOMAIN_EXTENDED, CredentialType.DomainExtended),
    ];

    public static CredentialType? ToKnown(CRED_TYPE type) =>
        Pairs.Where(pair => pair.Native == type).Select(pair => (CredentialType?)pair.Known).FirstOrDefault();

    public static CRED_TYPE? ToNative(CredentialType type) =>
        Pairs.Where(pair => pair.Known == type).Select(pair => (CRED_TYPE?)pair.Native).FirstOrDefault();
}
