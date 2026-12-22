using CredentialCleaner.Domain;
using Windows.Win32.Security.Credentials;

namespace CredentialCleaner.Windows.Tests;

public sealed class CredentialMapperTests
{
    private const string Target = "sample-target";
    private const string User = "tester";
    private const string Failed = "failed";

    private static readonly DateTimeOffset Written = new(2030, 1, 2, 3, 4, 5, TimeSpan.Zero);

    [Fact]
    public void Fields_are_taken_over()
    {
        var entry = Describe(CredentialMapper.Map(
            CRED_TYPE.CRED_TYPE_DOMAIN_PASSWORD, Target, User, Written.ToFileTime()));

        Assert.Equal(
            Describe(new CredentialId(CredentialType.DomainPassword, Target, User), Written),
            entry);
    }

    [Fact]
    public void Missing_user_and_date_stay_empty()
    {
        var entry = Describe(CredentialMapper.Map(
            CRED_TYPE.CRED_TYPE_GENERIC, Target, userName: null, fileTime: default));

        Assert.Equal(Describe(new CredentialId(CredentialType.Generic, Target, string.Empty), written: null), entry);
    }

    [Fact]
    public void Unknown_type_and_missing_target_are_rejected()
    {
        Assert.False(CredentialMapper.Map(default, Target, User, default).IsSuccess);
        Assert.False(CredentialMapper.Map(CRED_TYPE.CRED_TYPE_GENERIC, target: null, User, default).IsSuccess);
    }

    private static string Describe(CredentialId id, DateTimeOffset? written) => string.Join(Failed, id, written);

    private static string Describe(Result<CredentialEntry> result) =>
        result.Match(entry => Describe(entry.Id, entry.LastWritten), _ => Failed);
}
