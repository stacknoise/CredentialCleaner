using System.Collections.Immutable;
using System.Text.Json;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Liest den Verwendungsnachweis aus den Ressourcen der App.</summary>
public sealed class NoticeCatalog(Func<Stream?> openNotices) : INoticeCatalog
{
    public Result<ImmutableArray<ThirdPartyNotice>> Load() =>
        FileGuard.Run(() =>
        {
            using var stream = openNotices() ?? throw new FileNotFoundException();
            return JsonSerializer.Deserialize<ImmutableArray<ThirdPartyNotice>>(stream, JsonSerializerOptions.Web);
        });
}
