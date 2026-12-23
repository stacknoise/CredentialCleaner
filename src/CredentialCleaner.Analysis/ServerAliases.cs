using System.Collections.Immutable;
using System.Net;

namespace CredentialCleaner.Analysis;

/// <summary>Setzt einen Servernamen mit der IP-Adresse gleich, unter der es selbst einen Eintrag gibt.</summary>
internal sealed class ServerAliases
{
    private const int OnlyName = 1;

    private static readonly char[] Brackets = ['[', ']'];

    private readonly Dictionary<string, string> _aliases;

    public ServerAliases(IEnumerable<string> hosts, ImmutableDictionary<string, ImmutableArray<string>> addresses)
    {
        var known = hosts.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var literals = known.Where(IsAddress).Where(IsOneMachine).ToHashSet(StringComparer.OrdinalIgnoreCase);
        // Zeigen mehrere Namen auf dieselbe Adresse, etwa hinter einem Proxy, ist keiner eindeutig sie.
        _aliases = known
            .Where(host => !IsAddress(host))
            .Select(name => (Name: name, Address: FindStored(name, addresses, literals)))
            .Where(pair => pair.Address is not null)
            .GroupBy(pair => pair.Address!, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() == OnlyName)
            .ToDictionary(group => group.Single().Name, group => group.Key, StringComparer.OrdinalIgnoreCase);
    }

    public string Resolve(string host) => _aliases.GetValueOrDefault(host, host);

    private static string? FindStored(
        string name,
        ImmutableDictionary<string, ImmutableArray<string>> addresses,
        HashSet<string> literals) =>
        addresses.TryGetValue(name, out var found)
            ? found.Where(literals.Contains).Order(StringComparer.Ordinal).FirstOrDefault()
            : null;

    /// <summary>Gesperrte Namen zeigen oft auf 0.0.0.0 oder den eigenen Rechner.</summary>
    private static bool IsOneMachine(string host) =>
        !IPAddress.TryParse(host.Trim(Brackets), out var address)
            || !(IPAddress.IsLoopback(address)
                || address.Equals(IPAddress.Any)
                || address.Equals(IPAddress.IPv6Any));

    private static bool IsAddress(string host) =>
        Uri.CheckHostName(host) is UriHostNameType.IPv4 or UriHostNameType.IPv6;
}
