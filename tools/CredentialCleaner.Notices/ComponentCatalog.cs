using System.Diagnostics;
using System.Text.Json;
using System.Xml.Linq;

namespace CredentialCleaner.Notices;

/// <summary>Sammelt alle ausgelieferten Komponenten: NuGet-Pakete der App und Einträge aus ExternalComponents.json.</summary>
internal static class ComponentCatalog
{
    private const string DotNet = "dotnet";
    private const string LicenseNotAllowed = "Nicht erlaubte Lizenz in ExternalComponents.json: ";
    private const string LicenseCheckFailed = "nuget-license meldet eine unbekannte oder nicht erlaubte Lizenz: ";

    private static readonly string[] LicenseCheckArguments =
    [
        "nuget-license",
        "--input", RepositoryPaths.AppProject,
        "--include-transitive",
        "--allowed-license-types", RepositoryPaths.AllowedLicenses,
        "--licensefile-to-license-mappings", RepositoryPaths.LicenseFiles,
        "--ignored-packages", RepositoryPaths.BuildOnlyPackages,
        "--output", "Json",
    ];

    public static async Task<IReadOnlyList<ShippedComponent>> LoadAsync()
    {
        var packages = Parse<LicensedPackage>(await CheckLicensesAsync()).Select(FromPackage);
        var external = Parse<ExternalComponent>(await File.ReadAllTextAsync(RepositoryPaths.ExternalComponents))
            .Select(RequireAllowedLicense)
            .Select(FromExternal);
        return [.. packages.Concat(external).OrderBy(component => component.Name, StringComparer.Ordinal)];
    }

    private static async Task<string> CheckLicensesAsync()
    {
        using var process = Process.Start(
            new ProcessStartInfo(DotNet, LicenseCheckArguments) { RedirectStandardOutput = true })!;
        var output = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();
        return process.ExitCode is ExitCodes.Success
            ? output
            : throw new InvalidOperationException(LicenseCheckFailed + output);
    }

    private static ExternalComponent RequireAllowedLicense(ExternalComponent component) =>
        Parse<string>(File.ReadAllText(RepositoryPaths.AllowedLicenses)).Contains(component.License)
            ? component
            : throw new InvalidOperationException(LicenseNotAllowed + component);

    private static ShippedComponent FromPackage(LicensedPackage package)
    {
        var folder = new PackageFolder(package.PackageId, package.PackageVersion);
        return new(
            package.PackageId,
            package.PackageVersion,
            package.License,
            package.Copyright,
            package.PackageProjectUrl,
            folder.ReadLicense(),
            folder.ReadNotice());
    }

    private static ShippedComponent FromExternal(ExternalComponent component)
    {
        var version = ReadBuildProperty(component.VersionProperty);
        var folder = new PackageFolder(component.Package, version);
        return new(
            component.Name,
            version,
            component.License,
            component.Copyright,
            component.Url,
            component.LicenseFile is { } path ? TextFile.Read(path) : folder.ReadLicense(),
            folder.ReadNotice());
    }

    private static string ReadBuildProperty(string name) =>
        XDocument.Load(RepositoryPaths.BuildProperties).Descendants(name).Single().Value;

    private static T[] Parse<T>(string json) => JsonSerializer.Deserialize<T[]>(json, JsonFormat.Options)!;
}
