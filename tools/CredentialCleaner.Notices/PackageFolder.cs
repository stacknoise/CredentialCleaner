using System.Xml.Linq;

namespace CredentialCleaner.Notices;

/// <summary>Liest Lizenz- und Hinweistexte aus dem entpackten NuGet-Paket.</summary>
internal sealed class PackageFolder(string packageId, string version)
{
    private const string PackagesVariable = "NUGET_PACKAGES";
    private const string DefaultPackages = ".nuget/packages";
    private const string NuspecPattern = "*.nuspec";
    private const string LicenseElement = "license";
    private const string TypeAttribute = "type";
    private const string FileType = "file";
    private const string LicensePattern = "LICENSE*";
    private const string NoticePattern = "*NOTICE*.txt";
    private const string MissingLicenseText = "Kein Lizenztext im Paket ";

    private static readonly EnumerationOptions IgnoreCase = new() { MatchCasing = MatchCasing.CaseInsensitive };

    private readonly string _path = Path.Combine(FindPackages(), packageId.ToLowerInvariant(), version);

    public string ReadLicense() =>
        TextFile.Read(FindDeclaredLicense() ?? FindFile(LicensePattern)
            ?? throw new InvalidOperationException(MissingLicenseText + _path));

    public string? ReadNotice() => FindFile(NoticePattern) is { } path ? TextFile.Read(path) : null;

    private string? FindDeclaredLicense() =>
        XDocument.Load(Directory.EnumerateFiles(_path, NuspecPattern).Single())
            .Descendants()
            .Where(element => element.Name.LocalName == LicenseElement)
            .Where(element => element.Attribute(TypeAttribute)?.Value == FileType)
            .Select(element => Path.Combine(_path, element.Value))
            .SingleOrDefault();

    private string? FindFile(string pattern) =>
        Directory.EnumerateFiles(_path, pattern, IgnoreCase).Order(StringComparer.Ordinal).FirstOrDefault();

    private static string FindPackages() =>
        Environment.GetEnvironmentVariable(PackagesVariable)
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), DefaultPackages);
}
