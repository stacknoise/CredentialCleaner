using System.Globalization;
using System.Text.RegularExpressions;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Einzige Stelle, die aus einem Ziel den Server liest.</summary>
public static partial class TargetParser
{
    private const string HostGroup = "host";
    private const string PortGroup = "port";
    private const char RootLabelSeparator = '.';

    public static ServerAddress? FindServer(CredentialId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return FromUrl(id.Target)
            ?? FromMatch(RemoteDesktop().Match(id.Target))
            ?? (IsWindowsLogon(id.Type) ? FromMatch(HostWithPort().Match(id.Target)) : null);
    }

    private static bool IsWindowsLogon(CredentialType type) =>
        type is CredentialType.DomainPassword
            or CredentialType.DomainCertificate
            or CredentialType.DomainVisiblePassword
            or CredentialType.DomainExtended;

    private static ServerAddress? FromUrl(string target) =>
        Uri.TryCreate(Url().Match(target).Value, UriKind.Absolute, out var url) && url.IdnHost.Length > default(int)
            ? new ServerAddress(Normalize(url.IdnHost), url.IsDefaultPort ? null : url.Port)
            : null;

    private static ServerAddress? FromMatch(Match match) =>
        match.Success
            ? new ServerAddress(Normalize(match.Groups[HostGroup].Value), ReadPort(match.Groups[PortGroup]))
            : null;

    private static int? ReadPort(Group port) =>
        port.Success ? int.Parse(port.Value, CultureInfo.InvariantCulture) : null;

    private static string Normalize(string host) => host.TrimEnd(RootLabelSeparator).ToLowerInvariant();

    [GeneratedRegex(@"[a-z][a-z0-9+.\-]*://.+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Url();

    [GeneratedRegex(
        @"^TERMSRV/(?<host>[^:/\\*\s]+)(:(?<port>[0-9]{1,5}))?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex RemoteDesktop();

    [GeneratedRegex(@"^(?<host>[^:/\\*\s]+)(:(?<port>[0-9]{1,5}))?$", RegexOptions.CultureInvariant)]
    private static partial Regex HostWithPort();
}
