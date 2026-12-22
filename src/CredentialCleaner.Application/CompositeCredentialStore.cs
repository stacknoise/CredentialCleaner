using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Zeigt mehrere Speicher als einen. Scheitert einer, scheitert das Lesen.</summary>
public sealed class CompositeCredentialStore(ImmutableArray<ICredentialStore> stores) : ICredentialStore
{
    public bool CanHold(CredentialType type) => stores.Any(store => store.CanHold(type));

    public Result<ImmutableArray<CredentialEntry>> ReadAll() =>
        stores.Select(store => store.ReadAll())
            .Combine()
            .Map(lists => lists.SelectMany(list => list).ToImmutableArray());

    public Result<StoredCredential> Export(CredentialId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return Find(id.Type).Then(store => store.Export(id));
    }

    public Result<CredentialId> Write(StoredCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return Find(credential.Entry.Id.Type).Then(store => store.Write(credential));
    }

    public Result<CredentialId> Delete(Removal removal)
    {
        ArgumentNullException.ThrowIfNull(removal);
        return Find(removal.Entry.Type).Then(store => store.Delete(removal));
    }

    private Result<ICredentialStore> Find(CredentialType type) =>
        stores.FirstOrDefault(store => store.CanHold(type)) is { } found
            ? Result.Success(found)
            : Result.Failure<ICredentialStore>(ErrorCode.StoreUnavailable);
}
