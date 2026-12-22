using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Zeigt mehrere Speicher als einen. Scheitert einer, scheitert das Lesen.</summary>
public sealed class CompositeCredentialStore(ImmutableArray<ICredentialStore> stores) : ICredentialStore
{
    public Result<ImmutableArray<CredentialEntry>> ReadAll() =>
        stores.Aggregate(
            Result.Success(ImmutableArray<CredentialEntry>.Empty),
            (all, store) => Append(all, store.ReadAll()));

    private static Result<ImmutableArray<CredentialEntry>> Append(
        Result<ImmutableArray<CredentialEntry>> first,
        Result<ImmutableArray<CredentialEntry>> second) =>
        first.Match(
            head => second.Match(
                tail => Result.Success(head.AddRange(tail)),
                Result.Failure<ImmutableArray<CredentialEntry>>),
            Result.Failure<ImmutableArray<CredentialEntry>>);
}
