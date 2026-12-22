using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using CredentialCleaner.Tests.Contracts;

namespace CredentialCleaner.Windows.StoreTests;

public sealed class WebVaultStoreTests : CredentialStoreContract
{
    protected override string Prefix => OwnEntriesOnlyStore.Prefix;

    protected override ICredentialStore CreateStore() => new OwnEntriesOnlyStore(new WebVaultStore());

    [Fact]
    public void Web_entry_round_trips()
    {
        Written_entry_is_listed_exported_and_deleted(CredentialType.Web);
        Exported_entry_can_be_written_back_unchanged(CredentialType.Web);
        Deleting_a_missing_entry_fails(CredentialType.Web);
    }
}
