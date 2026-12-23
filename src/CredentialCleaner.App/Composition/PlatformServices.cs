using CredentialCleaner.Application;

namespace CredentialCleaner.App.Composition;

/// <summary>Alles, was die App vom Rechner braucht.</summary>
internal sealed record PlatformServices(
    ICredentialStore Store,
    IHostResolver Resolver,
    IInstalledPrograms Programs,
    ISecretProtector Protector,
    string DataFolder,
    string UserName);
