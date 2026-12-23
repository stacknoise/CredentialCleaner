using System.Collections.Immutable;

namespace CredentialCleaner.Analysis;

/// <summary>Setzt einen Servernamen mit der IP-Adresse gleich, unter der es selbst einen Eintrag gibt.</summary>
internal sealed class ServerAliases
{
    private readonly ImmutableHashSet<string> _literals;
    private readonly ImmutableDictionary<string, ImmutableArray<string>> _addresses;

    public ServerAliases(IEnumerable<string> hosts, ImmutableDictionary<string, ImmutableArray<string>> addresses)
    {
        _literals = hosts.Where(IsAddress).ToImmutableHashSet(StringComparer.OrdinalIgnoreCase);
        _addresses = addresses;
    }

    /// <summary>
    /// Zwei Namen mit derselben Adresse bleiben getrennt, weil hinter einer Adresse viele Dienste liegen können.
    /// Gleich sind sie erst, wenn auch die Adresse selbst gespeichert ist.
    /// </summary>
    public string Resolve(string host) =>
        !IsAddress(host) && _addresses.TryGetValue(host, out var found)
            ? found.Where(_literals.Contains).Order(StringComparer.Ordinal).FirstOrDefault() ?? host
            : host;

    private static bool IsAddress(string host) =>
        Uri.CheckHostName(host) is UriHostNameType.IPv4 or UriHostNameType.IPv6;
}
