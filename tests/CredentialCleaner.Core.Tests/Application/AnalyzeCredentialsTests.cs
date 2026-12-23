using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Application;

public sealed class AnalyzeCredentialsTests
{
    private const string Host = "files.example.test";

    [Fact]
    public async Task Report_names_unresolved_hosts_and_asks_each_host_once()
    {
        var resolver = new RecordingHostResolver(Host);
        var store = new InMemoryCredentialStore(Entry(Url), Entry(Url, userName: OtherUser));

        var rules = await RulesAsync(store, resolver, new CleanerSettings());

        Assert.Equal(Describe(RuleId.Unreachable, RuleId.Unreachable), rules);
        Assert.Equal([Host], resolver.Asked);
    }

    [Fact]
    public async Task Disabled_unreachable_rule_causes_no_network_request()
    {
        var resolver = new RecordingHostResolver(Host);
        var settings = new CleanerSettings { DisabledRules = [RuleId.Unreachable] };

        var rules = await RulesAsync(new InMemoryCredentialStore(Entry(Url)), resolver, settings);

        Assert.Empty(rules);
        Assert.Empty(resolver.Asked);
    }

    [Fact]
    public async Task Failing_store_fails_the_analysis()
    {
        var rules = await RulesAsync(new FailingCredentialStore(), new RecordingHostResolver(), new CleanerSettings());

        Assert.Equal(ErrorCode.AccessDenied.ToString(), rules);
    }

    [Fact]
    public void Composite_store_joins_all_entries()
    {
        var first = Entry(Url);
        var second = Entry(Url, CredentialType.Web);
        var store = new CompositeCredentialStore(
            [new InMemoryCredentialStore(first), new InMemoryCredentialStore(second)]);

        var entries = store.ReadAll().Match(all => all, _ => []);

        Assert.Equal([first, second], entries);
    }

    [Fact]
    public void Composite_store_fails_if_one_store_fails()
    {
        var store = new CompositeCredentialStore(
            [new FailingCredentialStore(), new InMemoryCredentialStore(Entry(Url))]);

        Assert.False(store.ReadAll().IsSuccess);
    }

    private static async Task<string> RulesAsync(
        ICredentialStore store,
        IHostResolver resolver,
        CleanerSettings settings)
    {
        var facts = new FixedFacts();
        var analyze = new AnalyzeCredentials(store, resolver, facts, facts, new InMemoryAuditLog(), new FixedClock());
        var result = await analyze.ExecuteAsync(settings, progress: null, TestContext.Current.CancellationToken);
        return result.Match(
            report => Describe([.. report.Entries.SelectMany(entry => entry.Findings).Select(f => f.Rule)]),
            error => error.ToString());
    }

    private static string Describe(params RuleId[] rules) => string.Concat(rules);
}
