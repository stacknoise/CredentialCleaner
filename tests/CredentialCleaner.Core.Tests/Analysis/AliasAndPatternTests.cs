using System.Collections.Immutable;
using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Analysis;

public sealed class AliasAndPatternTests
{
    private const string Name = "nas";
    private const string OtherName = "backup";
    private const string Address = "192.0.2.20";

    private readonly DuplicateRule _rule = new();

    private static AnalysisContext Resolved(params CredentialEntry[] entries) =>
        Context(entries) with
        {
            Addresses = new Dictionary<string, ImmutableArray<string>>
            {
                [Name] = [Address],
                [OtherName] = [Address],
            }.ToImmutableDictionary(),
        };

    [Fact]
    public void A_name_and_its_stored_address_are_the_same_server()
    {
        var newest = Entry(Address, CredentialType.DomainPassword, lastWritten: Recent);
        var older = Entry(Name, CredentialType.DomainPassword, lastWritten: Old);

        var finding = Assert.Single(_rule.Evaluate(Resolved(older, newest)));

        Assert.Equal(new Finding(older.Id, RuleId.Duplicate, IsPreselected: true, newest.Id), finding);
    }

    [Fact]
    public void Two_names_sharing_an_address_stay_separate() =>
        Assert.Empty(_rule.Evaluate(Resolved(
            Entry(Name, CredentialType.DomainPassword),
            Entry(OtherName, CredentialType.DomainPassword))));

    [Fact]
    public void Names_sharing_a_stored_address_stay_separate_too() =>
        Assert.Empty(_rule.Evaluate(Resolved(
            Entry(Name, CredentialType.DomainPassword, lastWritten: Old),
            Entry(OtherName, CredentialType.DomainPassword),
            Entry(Address, CredentialType.DomainPassword, userName: OtherName))));

    [Theory]
    [InlineData("0.0.0.0")]
    [InlineData("127.0.0.1")]
    public void A_blocked_name_is_not_the_stored_address(string address)
    {
        var context = Context(
            Entry(Name, CredentialType.DomainPassword, lastWritten: Old),
            Entry(address, CredentialType.DomainPassword, lastWritten: Recent)) with
        {
            Addresses = new Dictionary<string, ImmutableArray<string>> { [Name] = [address] }.ToImmutableDictionary(),
        };

        Assert.Empty(_rule.Evaluate(context));
    }

    [Theory]
    [InlineData("TERMSRV/*.example.test", "TERMSRV/files.example.test", true)]
    [InlineData("termsrv/FILES", "TERMSRV/files", true)]
    [InlineData("192.0.2.*", "192.0.2.20", true)]
    [InlineData("192.0.2.*", "192x0x2x20", false)]
    [InlineData("files", "files.example.test", false)]
    [InlineData("a*b", "a", false)]
    public void Exception_patterns_allow_a_wildcard(string pattern, string target, bool expected) =>
        Assert.Equal(expected, TargetPattern.Matches(pattern, target));
}
