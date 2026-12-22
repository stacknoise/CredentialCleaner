using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Analysis;

public sealed class DuplicateRuleTests
{
    private const string Spelled = "HTTPS://FILES.example.test:443/";
    private const string Elsewhere = "https://other.example.test";

    private readonly DuplicateRule _rule = new();

    [Fact]
    public void Older_entry_is_preselected_and_the_newest_stays()
    {
        var newest = Entry(Url, lastWritten: Recent);
        var older = Entry(Spelled, lastWritten: Old);

        var finding = Assert.Single(_rule.Evaluate(Context(older, newest)));

        Assert.Equal(new Finding(older.Id, RuleId.Duplicate, IsPreselected: true, newest.Id), finding);
    }

    [Theory]
    [InlineData(Elsewhere, CredentialType.Generic, User)]
    [InlineData(Spelled, CredentialType.DomainPassword, User)]
    [InlineData(Spelled, CredentialType.Generic, OtherUser)]
    public void Different_server_type_or_user_is_no_duplicate(string target, CredentialType type, string user) =>
        Assert.Empty(_rule.Evaluate(Context(Entry(Url), Entry(target, type, user))));

    [Theory]
    [InlineData("TERMSRV/files.example.test")]
    [InlineData("git:https://files.example.test")]
    [InlineData("ftp://files.example.test")]
    [InlineData("https://files.example.test/team")]
    [InlineData("https://team@files.example.test")]
    [InlineData("https://files.example.test?tenant=a")]
    public void Another_service_on_the_same_server_is_only_a_hint(string other)
    {
        var newest = Entry(Url, lastWritten: Recent);

        var finding = Assert.Single(_rule.Evaluate(Context(Entry(other, lastWritten: Old), newest)));

        Assert.False(finding.IsPreselected);
        Assert.Equal(newest.Id, finding.SameAs);
    }

    [Fact]
    public void Entries_without_user_name_are_not_compared() =>
        Assert.Empty(_rule.Evaluate(Context(
            Entry(Url, userName: string.Empty),
            Entry(Spelled, userName: string.Empty))));

    [Theory]
    [InlineData(CredentialType.Generic)]
    [InlineData(CredentialType.Web)]
    public void A_single_entry_is_no_duplicate(CredentialType type) =>
        Assert.Empty(_rule.Evaluate(Context(Entry(Url, type))));

    [Fact]
    public void Entries_of_equal_age_keep_the_first_target()
    {
        var kept = Entry(Spelled, lastWritten: Old);
        var other = Entry(Url, lastWritten: Old);

        var finding = Assert.Single(_rule.Evaluate(Context(other, kept)));

        Assert.Equal((other.Id, kept.Id), (finding.Entry, finding.SameAs));
    }

    [Fact]
    public void Web_duplicates_are_all_hints()
    {
        var first = Entry(Url, CredentialType.Web);
        var second = Entry(Spelled, CredentialType.Web);

        var findings = _rule.Evaluate(Context(first, second)).ToList();

        Assert.Equal([first.Id, second.Id], findings.Select(finding => finding.Entry));
        Assert.All(findings, finding => Assert.False(finding.IsPreselected));
        Assert.Equal([second.Id, first.Id], findings.Select(finding => finding.SameAs));
    }
}
