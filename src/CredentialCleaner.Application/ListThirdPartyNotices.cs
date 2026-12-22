using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

public sealed class ListThirdPartyNotices(INoticeCatalog catalog)
{
    public Task<Result<ImmutableArray<ThirdPartyNotice>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(catalog.Load());
    }
}
