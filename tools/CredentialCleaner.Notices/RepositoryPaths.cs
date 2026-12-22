namespace CredentialCleaner.Notices;

/// <summary>Pfade relativ zur Wurzel des Repositorys, aus der das Werkzeug gestartet wird.</summary>
internal static class RepositoryPaths
{
    public const string AppProject = "src/CredentialCleaner.App/CredentialCleaner.App.csproj";
    public const string EmbeddedNotices = "src/CredentialCleaner.App/ThirdPartyNotices.json";
    public const string PublishedNotices = "THIRD-PARTY-NOTICES.md";
    public const string BuildProperties = "Directory.Build.props";
    public const string ExternalComponents = "tools/ExternalComponents.json";
    public const string AllowedLicenses = "tools/licenses/allowed-licenses.json";
    public const string LicenseFiles = "tools/licenses/license-files.json";
    public const string BuildOnlyPackages = "tools/licenses/build-only-packages.json";
}
