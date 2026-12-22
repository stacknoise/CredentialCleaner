using System.Net;
using System.Net.Sockets;
using CredentialCleaner.Application;

namespace CredentialCleaner.Windows;

/// <summary>Prüft, ob sich ein Servername auflösen lässt.</summary>
public sealed class DnsHostResolver : IHostResolver
{
    public async Task<bool> CanResolveAsync(string host, CancellationToken cancellationToken)
    {
        try
        {
            await Dns.GetHostAddressesAsync(host, cancellationToken);
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            // Zu lange oder ungültige Namen lassen sich nicht auflösen.
            return false;
        }
    }
}
