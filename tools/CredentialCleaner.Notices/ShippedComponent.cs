namespace CredentialCleaner.Notices;

/// <summary>Eine Komponente, die mit der App ausgeliefert wird, samt vollständigem Lizenztext.</summary>
internal sealed record ShippedComponent(
    string Name,
    string Version,
    string License,
    string? Copyright,
    string? Url,
    string LicenseText,
    string? NoticeText);

/// <summary>Eintrag aus <c>tools/ExternalComponents.json</c>.</summary>
internal sealed record ExternalComponent(
    string Name,
    string Package,
    string VersionProperty,
    string License,
    string Copyright,
    string Url,
    string? LicenseFile);

/// <summary>Zeile aus der Ausgabe von <c>nuget-license</c>.</summary>
internal sealed record LicensedPackage(
    string PackageId,
    string PackageVersion,
    string License,
    string? Copyright,
    string? PackageProjectUrl);
