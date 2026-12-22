using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Tests.Contracts;

/// <summary>So verhält sich jede Umsetzung von <see cref="ICredentialStore"/>.</summary>
public abstract class CredentialStoreContract
{
    private const string Secret = "invented-secret";
    private const string DefaultPrefix = "contract-";
    private const string PlainGuid = "N";
    private const string UserName = "tester";
    private const string TargetSuffix = ".example.test";

    protected abstract ICredentialStore CreateStore();

    /// <summary>Jeder Lauf braucht ein eigenes Ziel.</summary>
    protected virtual string Prefix => DefaultPrefix;

    protected void Written_entry_is_listed_exported_and_deleted(CredentialType type, string userName = UserName)
    {
        var store = CreateStore();
        var stored = Sample(type, userName, Secret);
        var id = stored.Entry.Id;

        Value(store.Write(stored));
        Assert.Contains(Value(store.ReadAll()), entry => entry.Id == id);
        var exported = Value(store.Export(id));
        Assert.Equal(stored.Secrets.Password, exported.Secrets.Password);
        Value(store.Delete(new Removal(id, [])));

        Assert.DoesNotContain(Value(store.ReadAll()), entry => entry.Id == id);
        Assert.Equal(ErrorCode.NotFound, store.Export(id).FindError());
    }

    protected void Exported_entry_can_be_written_back_unchanged(CredentialType type, string userName = UserName)
    {
        var store = CreateStore();
        var stored = Sample(type, userName, Secret);
        var removal = new Removal(stored.Entry.Id, []);

        Value(store.Write(stored));
        var exported = Value(store.Export(removal.Entry));
        Value(store.Delete(removal));
        Value(store.Write(exported));
        var again = Value(store.Export(removal.Entry));
        Value(store.Delete(removal));

        AssertSame(exported.Secrets, again.Secrets);
    }

    protected void Deleting_a_missing_entry_fails(CredentialType type)
    {
        var missing = new Removal(Sample(type, UserName, Secret).Entry.Id, []);

        Assert.Equal(ErrorCode.NotFound, CreateStore().Delete(missing).FindError());
    }

    protected StoredCredential Sample(CredentialType type, string userName, string password)
    {
        var id = new CredentialId(type, Prefix + Guid.NewGuid().ToString(PlainGuid) + TargetSuffix, userName);
        var secrets = new CredentialSecrets
        {
            Password = Readable(type) ? System.Text.Encoding.Unicode.GetBytes(password) : [],
            Persistence = (uint)Persistence.LocalMachine,
        };
        return new StoredCredential(
            Value(CredentialEntry.Create(id, lastWritten: null)),
            secrets);
    }

    protected static T Value<T>(Result<T> result)
        where T : notnull =>
        result.Match(value => value, error => throw new InvalidOperationException(error.ToString()));

    /// <summary>Windows gibt das Kennwort von Windows-Anmeldungen nicht heraus, Zertifikate haben keines.</summary>
    private static bool Readable(CredentialType type) =>
        type is CredentialType.Generic or CredentialType.DomainVisiblePassword or CredentialType.Web;

    private static void AssertSame(CredentialSecrets expected, CredentialSecrets actual)
    {
        Assert.Equal(expected.Password, actual.Password);
        Assert.Equal(expected.Comment, actual.Comment);
        Assert.Equal(expected.Alias, actual.Alias);
        Assert.Equal(expected.Persistence, actual.Persistence);
        Assert.Equal(expected.Attributes.Select(field => field.Keyword), actual.Attributes.Select(field => field.Keyword));
        Assert.Equal(expected.Attributes.SelectMany(field => field.Value), actual.Attributes.SelectMany(field => field.Value));
    }

    private enum Persistence
    {
        LocalMachine = 2,
    }
}
