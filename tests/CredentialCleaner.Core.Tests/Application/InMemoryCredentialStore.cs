using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Application;

/// <summary>Verhält sich wie der Windows-Speicher: Er gibt Kopien heraus und datiert beim Schreiben neu.</summary>
internal sealed class InMemoryCredentialStore : ICredentialStore
{
    private readonly List<StoredCredential> _items;

    public InMemoryCredentialStore(params CredentialEntry[] entries) =>
        _items = [.. entries.Select(entry => new StoredCredential(entry, SecretsOf(entry.Id)))];

    public Func<CredentialId, ErrorCode?> DeleteError { get; set; } = _ => null;

    public List<Removal> Removed { get; } = [];

    public static CredentialSecrets SecretsOf(CredentialId id) =>
        new() { Password = System.Text.Encoding.Unicode.GetBytes(id.Target) };

    public bool CanHold(CredentialType type) => true;

    public Result<ImmutableArray<CredentialEntry>> ReadAll() =>
        Result.Success(_items.Select(item => item.Entry).ToImmutableArray());

    public Result<StoredCredential> Export(CredentialId id) =>
        Find(id).Map(found => found with
        {
            Secrets = found.Secrets with { Password = [.. found.Secrets.Password] },
        });

    public Result<CredentialId> Write(StoredCredential credential)
    {
        var id = credential.Entry.Id;
        _items.RemoveAll(item => CredentialIdentity.SameSlot(item.Entry.Id, id));
        var entry = CredentialEntry.Create(id, CredentialEntryBuilder.Now);
        return entry.Map(dated =>
        {
            var secrets = credential.Secrets with { Password = [.. credential.Secrets.Password] };
            _items.Add(new StoredCredential(dated, secrets));
            return id;
        });
    }

    public Result<CredentialId> Delete(Removal removal)
    {
        Removed.Add(removal);
        return DeleteError(removal.Entry) is { } error
            ? Result.Failure<CredentialId>(error)
            : Find(removal.Entry).Map(found =>
            {
                _items.Remove(found);
                return removal.Entry;
            });
    }

    private Result<StoredCredential> Find(CredentialId id) =>
        _items.FirstOrDefault(item => item.Entry.Id == id) is { } found
            ? Result.Success(found)
            : Result.Failure<StoredCredential>(ErrorCode.NotFound);
}
