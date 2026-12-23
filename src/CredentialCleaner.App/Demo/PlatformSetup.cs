using CredentialCleaner.App.Composition;
using CredentialCleaner.Windows;

namespace CredentialCleaner.App.Demo;

/// <summary>Nur mit DemoData=true: Beispieldaten statt Anmeldespeicher und Netzwerk.</summary>
internal static class PlatformSetup
{
    private const string FolderName = "CredentialCleaner-Demo";
    private const string UserName = @"DESKTOP-7QK\m.weber";

    public static PlatformServices Create() =>
        new(
            new DemoCredentialStore(),
            new DemoHostResolver(),
            new DemoPrograms(),
            new DpapiSecretProtector(),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), FolderName),
            UserName);
}
