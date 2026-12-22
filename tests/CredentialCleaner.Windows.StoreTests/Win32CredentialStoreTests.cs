using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using CredentialCleaner.Tests.Contracts;

namespace CredentialCleaner.Windows.StoreTests;

public sealed class Win32CredentialStoreTests : CredentialStoreContract
{
    private const string UserName = "tester";
    private const string Comment = "invented comment";
    private const string Keyword = "invented-field";

    private static readonly byte[] FieldValue = [1, 2, 3];

    protected override string Prefix => OwnEntriesOnlyStore.Prefix;

    protected override ICredentialStore CreateStore() => new OwnEntriesOnlyStore(new Win32CredentialStore());

    [Theory]
    [InlineData(CredentialType.Generic)]
    [InlineData(CredentialType.DomainPassword)]
    [InlineData(CredentialType.DomainVisiblePassword)]
    public void Password_entry_round_trips(CredentialType type)
    {
        Written_entry_is_listed_exported_and_deleted(type);
        Exported_entry_can_be_written_back_unchanged(type);
        Deleting_a_missing_entry_fails(type);
    }

    [Theory]
    [InlineData(CredentialType.GenericCertificate)]
    [InlineData(CredentialType.DomainCertificate)]
    public void Certificate_reference_round_trips(CredentialType type)
    {
        var reference = CertificateReference.Invented();

        Written_entry_is_listed_exported_and_deleted(type, reference);
        Exported_entry_can_be_written_back_unchanged(type, reference);
    }

    [Fact]
    public void Comment_and_fields_survive()
    {
        var store = CreateStore();
        var stored = WithDetails(Sample(CredentialType.Generic, UserName, Comment));

        Value(store.Write(stored));
        var exported = Value(store.Export(stored.Entry.Id));
        Value(store.Delete(new Removal(stored.Entry.Id, [])));

        Assert.Equal(Comment, exported.Secrets.Comment);
        Assert.Equal(Keyword, Assert.Single(exported.Secrets.Attributes).Keyword);
        Assert.Equal(FieldValue, exported.Secrets.Attributes[default].Value);
        Assert.NotNull(exported.Entry.LastWritten);
    }

    private static StoredCredential WithDetails(StoredCredential sample) =>
        sample with
        {
            Secrets = sample.Secrets with
            {
                Comment = Comment,
                Attributes = [new CredentialField(Keyword, default, FieldValue)],
            },
        };
}
