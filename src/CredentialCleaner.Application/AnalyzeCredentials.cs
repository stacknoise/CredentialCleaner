using System.Collections.Immutable;
using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Sammelt alle Fakten und lässt die Regeln darauf rechnen.</summary>
public sealed class AnalyzeCredentials(
    ICredentialStore store,
    IHostResolver resolver,
    IInstalledPrograms programs,
    IKnownTargetsSource knownTargets,
    TimeProvider clock)
{
    private readonly RuleEngine _engine = RuleEngine.CreateDefault();

    public Task<Result<AnalysisReport>> ExecuteAsync(CleanerSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return store.ReadAll().Match(
            entries => AnalyzeAsync(entries, settings, cancellationToken),
            error => Task.FromResult(Result.Failure<AnalysisReport>(error)));
    }

    private async Task<Result<AnalysisReport>> AnalyzeAsync(
        ImmutableArray<CredentialEntry> entries,
        CleanerSettings settings,
        CancellationToken cancellationToken)
    {
        var context = new AnalysisContext(
            entries,
            settings,
            knownTargets.Load(),
            clock.GetUtcNow(),
            await FindUnresolvedAsync(entries, settings, cancellationToken),
            programs.ReadNames());
        return Result.Success(_engine.Evaluate(context));
    }

    /// <summary>Ist die Regel aus, gibt es auch keine Anfrage ins Netz.</summary>
    private async Task<ImmutableHashSet<string>> FindUnresolvedAsync(
        ImmutableArray<CredentialEntry> entries,
        CleanerSettings settings,
        CancellationToken cancellationToken)
    {
        var hosts = settings.DisabledRules.Contains(RuleId.Unreachable)
            ? []
            : entries.Select(entry => TargetParser.FindServer(entry.Id)?.Host).OfType<string>().Distinct().ToArray();
        var resolved = await Task.WhenAll(hosts.Select(host => resolver.CanResolveAsync(host, cancellationToken)));
        return [.. hosts.Where((_, index) => !resolved[index])];
    }
}
