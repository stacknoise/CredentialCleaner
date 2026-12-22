using System.Globalization;
using System.Text.RegularExpressions;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Einzige Stelle, die aus einem Ziel den Server liest.</summary>
public static partial class TargetParser
{
    private const string HostGroup = "host";
    private const string PortGroup = "port";
    private const string RemoteDesktopService = "termsrv";
    private const char RootLabelSeparator = '.';
    private const char PathSeparator = '/';

    public static ServerAddress? FindServer(CredentialId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return FromUrl(id.Target)
            ?? FromMatch(RemoteDesktop().Match(id.Target), RemoteDesktopService)
            ?? (IsWindowsLogon(id.Type) ? FromMatch(HostWithPort().Match(id.Target), string.Empty) : null);
    }

    private static bool IsWindowsLogon(CredentialType type) =>
        type is CredentialType.DomainPassword
            or CredentialType.DomainCertificate
            or CredentialType.DomainVisiblePassword
            or CredentialType.DomainExtended;

    private static ServerAddress? FromUrl(string target)
    {
        var match = Url().Match(target);
        return Uri.TryCreate(match.Value, UriKind.Absolute, out var url) && ReadHost(url) is { } host
            ? new ServerAddress(host, url.IsDefaultPort ? null : url.Port, ReadService(target[..match.Index], url))
            : null;
    }

    /// <summary>Manche Namen nimmt <see cref="Uri"/> an und lehnt sie erst beim Umwandeln ab.</summary>
    private static string? ReadHost(Uri url)
    {
        try
        {
            return url.IdnHost.Length > default(int) ? Normalize(url.IdnHost) : null;
        }
        catch (UriFormatException)
        {
            return null;
        }
    }

    private static string ReadService(string prefix, Uri url) =>
        string.Join(
            PathSeparator,
            prefix.ToLowerInvariant(),
            url.Scheme,
            url.AbsolutePath.Trim(PathSeparator),
            url.UserInfo,
            url.Query);

    private static ServerAddress? FromMatch(Match match, string service) =>
        match.Success
            ? new ServerAddress(
                Normalize(match.Groups[HostGroup].Value), ReadPort(match.Groups[PortGroup]), service)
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
