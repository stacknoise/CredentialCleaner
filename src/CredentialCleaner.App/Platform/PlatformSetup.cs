using CredentialCleaner.App.Composition;
using CredentialCleaner.Application;
using CredentialCleaner.Windows;

namespace CredentialCleaner.App.Platform;

/// <summary>Der echte Anmeldespeicher dieses Kontos.</summary>
internal static class PlatformSetup
{
    private static readonly System.Text.CompositeFormat UserFormat = System.Text.CompositeFormat.Parse(@"{0}\{1}");

    public static PlatformServices Create() =>
        new(
            new CompositeCredentialStore([new Win32CredentialStore(), new WebVaultStore()]),
            new DnsHostResolver(),
            new RegistryInstalledPrograms(),
            new DpapiSecretProtector(),
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nameof(CredentialCleaner)),
            string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                UserFormat,
                Environment.UserDomainName,
                Environment.UserName));
}
