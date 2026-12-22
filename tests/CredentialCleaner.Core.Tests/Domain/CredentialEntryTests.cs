using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Domain;

public sealed class CredentialEntryTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Entry_without_target_is_rejected(string target)
    {
        var result = CredentialEntry.Create(
            new CredentialId(CredentialType.Generic, target, CredentialEntryBuilder.User),
            lastWritten: null);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void Entry_keeps_identity_and_date()
    {
        var entry = CredentialEntryBuilder.Entry(
            CredentialEntryBuilder.Url, lastWritten: CredentialEntryBuilder.Old);

        Assert.Equal(CredentialEntryBuilder.Url, entry.Id.Target);
        Assert.Equal(CredentialEntryBuilder.Old, entry.LastWritten);
    }
}
