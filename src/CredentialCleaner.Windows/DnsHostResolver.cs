using System.Collections.Immutable;
using System.Net;
using System.Net.Sockets;
using CredentialCleaner.Application;

namespace CredentialCleaner.Windows;

/// <summary>Löst Servernamen über Windows auf.</summary>
public sealed class DnsHostResolver : IHostResolver
{
    public async Task<ImmutableArray<string>> ResolveAsync(string host, CancellationToken cancellationToken)
    {
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host, cancellationToken);
            return [.. addresses.Select(address => address.ToString())];
        }
        catch (SocketException)
        {
            return [];
        }
        catch (ArgumentException)
        {
            // Zu lange oder ungültige Namen lassen sich nicht auflösen.
            return [];
        }
    }
}
