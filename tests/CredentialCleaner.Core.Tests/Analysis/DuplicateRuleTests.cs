using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Analysis;

public sealed class DuplicateRuleTests
{
    private const string Spelled = "git:https://FILES.example.test/";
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

    [Fact]
    public void Entries_without_user_name_are_not_compared() =>
        Assert.Empty(_rule.Evaluate(Context(
            Entry(Url, userName: string.Empty),
            Entry(Spelled, userName: string.Empty))));

    [Fact]
    public void Web_duplicates_are_all_hints()
    {
        var first = Entry(Url, CredentialType.Web);
        var second = Entry(Spelled, CredentialType.Web);

        var findings = _rule.Evaluate(Context(first, second)).ToList();

        Assert.Equal([first.Id, second.Id], findings.Select(finding => finding.Entry));
        Assert.All(findings, finding => Assert.False(finding.IsPreselected));
    }
}
