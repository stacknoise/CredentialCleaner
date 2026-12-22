using System.Collections.Immutable;
using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Analysis;

public sealed class SingleEntryRuleTests
{
    private const string Host = "files.example.test";
    private const string ProgramTarget = "sample suite login";
    private const string InstalledProgram = "The SAMPLE Studio";

    [Theory]
    [InlineData(-1, true)]
    [InlineData(0, false)]
    [InlineData(1, false)]
    public void Entry_is_outdated_only_beyond_the_limit(int daysFromLimit, bool outdated)
    {
        var limit = Now.AddMonths(-CleanerSettings.DefaultOutdatedAfterMonths);
        var entry = Entry(Url, lastWritten: limit.AddDays(daysFromLimit));

        var findings = new OutdatedRule().Evaluate(Context(entry)).ToList();

        Assert.Equal(outdated, findings.Count > default(int));
        Assert.All(findings, finding => Assert.False(finding.IsPreselected));
    }

    [Fact]
    public void Entry_without_date_is_never_outdated() =>
        Assert.Empty(new OutdatedRule().Evaluate(Context(Entry(Url, CredentialType.Web))));

    [Fact]
    public void Unresolved_host_is_a_hint()
    {
        var context = Context(Entry(Url)) with { UnresolvedHosts = [Host] };

        var finding = Assert.Single(new UnreachableRule().Evaluate(context));

        Assert.False(finding.IsPreselected);
    }

    [Fact]
    public void Resolved_host_is_not_reported() =>
        Assert.Empty(new UnreachableRule().Evaluate(Context(Entry(Url), Entry(ProgramTarget))));

    [Fact]
    public void Entry_of_a_removed_program_is_orphaned()
    {
        var finding = Assert.Single(new OrphanedRule().Evaluate(Context(Entry(ProgramTarget), Entry(Url))));

        Assert.Equal(RuleId.Orphaned, finding.Rule);
        Assert.True(finding.IsPreselected);
    }

    [Fact]
    public void Entry_of_an_installed_program_stays()
    {
        var context = Context(Entry(ProgramTarget)) with { InstalledPrograms = [UnrelatedProgram, InstalledProgram] };

        Assert.Empty(new OrphanedRule().Evaluate(context));
    }

    [Fact]
    public void Nothing_is_orphaned_without_a_program_list()
    {
        var context = Context(Entry(ProgramTarget)) with { InstalledPrograms = ImmutableArray<string>.Empty };

        Assert.Empty(new OrphanedRule().Evaluate(context));
    }
}
