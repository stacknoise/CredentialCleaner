using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Liefert die ausgelieferten Fremdkomponenten.</summary>
public interface INoticeCatalog
{
    public Result<ImmutableArray<ThirdPartyNotice>> Load();
}
