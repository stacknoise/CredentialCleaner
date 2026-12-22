using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using CredentialCleaner.Tests.Contracts;

namespace CredentialCleaner.Core.Tests.Application;

public sealed class InMemoryStoreContractTests : CredentialStoreContract
{
    protected override ICredentialStore CreateStore() => _store;

    private readonly InMemoryCredentialStore _store = new();

    [Theory]
    [InlineData(CredentialType.Generic)]
    [InlineData(CredentialType.DomainPassword)]
    [InlineData(CredentialType.Web)]
    public void In_memory_store_follows_the_contract(CredentialType type)
    {
        Written_entry_is_listed_exported_and_deleted(type);
        Exported_entry_can_be_written_back_unchanged(type);
        Deleting_a_missing_entry_fails(type);
    }
}
