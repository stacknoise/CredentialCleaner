namespace CredentialCleaner.Domain;

/// <summary>Eine ausgelieferte Fremdkomponente samt vollständigem Lizenztext.</summary>
public sealed record ThirdPartyNotice(
    string Name,
    string Version,
    string License,
    string? Copyright,
    string? Url,
    string LicenseText,
    string? NoticeText);
