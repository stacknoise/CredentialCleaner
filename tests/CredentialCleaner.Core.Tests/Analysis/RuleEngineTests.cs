using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Analysis;

public sealed class RuleEngineTests
{
    private const string SystemTarget = "SYSTEM/device";
    private const string OwnException = "git:https://files.example.test";

    private readonly RuleEngine _engine = RuleEngine.CreateDefault();

    [Theory]
    [InlineData(SystemTarget, CredentialType.Generic)]
    [InlineData(OwnException, CredentialType.Generic)]
    [InlineData(Url, CredentialType.DomainExtended)]
    public void Protected_entry_gets_no_finding(string target, CredentialType type)
    {
        var context = Context(Entry(target, type, lastWritten: Old)) with
        {
            Settings = new CleanerSettings().Excluding(OwnException.ToUpperInvariant()),
        };

        var assessed = Assert.Single(_engine.Evaluate(context).Entries);

        Assert.True(assessed.IsProtected);
        Assert.Empty(assessed.Findings);
    }

    [Fact]
    public void Protected_entry_does_not_make_others_duplicates()
    {
        var context = Context(Entry(Url), Entry(OwnException)) with
        {
            Settings = new CleanerSettings().Excluding(OwnException),
        };

        Assert.All(_engine.Evaluate(context).Entries, assessed => Assert.Empty(assessed.Findings));
    }

    [Fact]
    public void Findings_of_all_rules_are_collected_per_entry()
    {
        var context = Context(Entry(Url, lastWritten: Old), Entry(OwnException, lastWritten: Recent));

        var older = _engine.Evaluate(context).Entries[default];

        Assert.Equal([RuleId.Outdated, RuleId.Duplicate], older.Findings.Select(finding => finding.Rule));
        Assert.True(older.IsPreselected);
    }

    [Fact]
    public void Disabled_rule_is_skipped()
    {
        var context = Context(Entry(Url, lastWritten: Old)) with
        {
            Settings = new CleanerSettings { DisabledRules = [RuleId.Outdated] },
        };

        Assert.Empty(Assert.Single(_engine.Evaluate(context).Entries).Findings);
    }
}
