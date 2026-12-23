using CredentialCleaner.Domain;

namespace CredentialCleaner.App.Demo;

/// <summary>Erfundene Einträge aus den Mocks.</summary>
internal static class DemoEntries
{
    private const string NoUser = "";
    private const string Weber = "m.weber";
    private const string Mail = "m.weber@altfirma.example";
    private const string Nas = "nas-admin";

    public static IList<(CredentialId Id, DateTimeOffset? Written)> All { get; } =
    [
        Windows("TERMSRV/srv-files-01.alt.local", @"ALTFIRMA\m.weber", new(2023, 3, 14, 9, 12, 0, default)),
        Generic("git:https://github.com", "mweber-dev", new(2026, 11, 2, 17, 4, 0, default)),
        Generic("git:https://gitlab.altfirma.example", Weber, new(2022, 8, 19, 8, 30, 0, default)),
        Generic("git:https://build.altfirma.example", Weber, new(2022, 5, 4, 11, 0, 0, default)),
        Generic("MicrosoftOffice16_Data:SSPI:" + Mail, Mail, new(2024, 1, 5, 7, 45, 0, default)),
        Windows("192.168.178.20", Nas, new(2026, 9, 21, 19, 20, 0, default)),
        Windows("nas-keller", Nas, new(2025, 2, 3, 20, 10, 0, default)),
        Generic("Adobe App Info (Teil 1)", NoUser, new(2024, 6, 11, 13, 0, 0, default)),
        Generic("WindowsLive:target=virtualapp/didlogical", Mail, new(2026, 12, 18, 6, 0, 0, default)),
        Windows("TERMSRV/192.168.10.44", "Administrator", new(2023, 10, 27, 15, 35, 0, default)),
        Generic("OneDrive Cached Credential", Weber, new(2026, 12, 15, 12, 0, 0, default)),
        Generic("git:https://dev.azure.example", Mail, new(2026, 10, 7, 9, 0, 0, default)),
        Windows("fileserver.example", @"BEISPIEL\m.weber", new(2026, 8, 30, 8, 0, 0, default)),
        (new CredentialId(CredentialType.Web, "https://portal.example", Mail), null),
        (new CredentialId(CredentialType.Web, "https://shop.example", Weber), null),
        (new CredentialId(CredentialType.GenericCertificate, "vpn.example", Weber), new DateTimeOffset(2026, 4, 2, 10, 0, 0, default)),
    ];

    private static (CredentialId Id, DateTimeOffset? Written) Windows(string target, string user, DateTimeOffset written) =>
        (new CredentialId(CredentialType.DomainPassword, target, user), written);

    private static (CredentialId Id, DateTimeOffset? Written) Generic(string target, string user, DateTimeOffset written) =>
        (new CredentialId(CredentialType.Generic, target, user), written);
}
