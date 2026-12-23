using System.Collections.Immutable;
using CredentialCleaner.Application;

namespace CredentialCleaner.App.Demo;

/// <summary>Kein Netzwerk: feste Adressen, ein Name lässt sich nicht auflösen.</summary>
internal sealed class DemoHostResolver : IHostResolver
{
    private const string Unknown = "srv-files-01.alt.local";
    private const string Keller = "nas-keller";
    private const string KellerAddress = "192.168.178.20";
    private const string OtherAddress = "192.0.2.10";

    private static readonly TimeSpan Delay = TimeSpan.FromMilliseconds(400);

    public async Task<ImmutableArray<string>> ResolveAsync(string host, CancellationToken cancellationToken)
    {
        await Task.Delay(Delay, cancellationToken);
        return host == Unknown ? [] : [host == Keller ? KellerAddress : OtherAddress];
    }
}
