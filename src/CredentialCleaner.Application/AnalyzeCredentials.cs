using System.Collections.Immutable;
using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Schritte einer Analyse in ihrer Reihenfolge.</summary>
public enum AnalysisStage
{
    Reading,
    Resolving,
    Assessing,
}

/// <summary>Meldet den begonnenen Schritt.</summary>
/// <param name="Stage">Laufender Schritt.</param>
/// <param name="EntryCount">Gelesene Einträge, sobald bekannt.</param>
public sealed record AnalysisProgress(AnalysisStage Stage, int EntryCount);

/// <summary>Liest den Speicher, sammelt alle Fakten und bewertet sie mit den Regeln.</summary>
public sealed class AnalyzeCredentials(
    ICredentialStore store,
    IHostResolver resolver,
    IInstalledPrograms programs,
    IKnownTargetsSource knownTargets,
    IAuditLog log,
    TimeProvider clock)
{
    private readonly RuleEngine _engine = RuleEngine.CreateDefault();

    public Task<Result<AnalysisReport>> ExecuteAsync(
        CleanerSettings settings,
        IProgress<AnalysisProgress>? progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        progress?.Report(new AnalysisProgress(AnalysisStage.Reading, default));
        return store.ReadAll().Match(
            entries => AnalyzeAsync(entries, settings, progress, cancellationToken),
            error => Task.FromResult(Result.Failure<AnalysisReport>(error)));
    }

    private async Task<Result<AnalysisReport>> AnalyzeAsync(
        ImmutableArray<CredentialEntry> entries,
        CleanerSettings settings,
        IProgress<AnalysisProgress>? progress,
        CancellationToken cancellationToken)
    {
        progress?.Report(new AnalysisProgress(AnalysisStage.Resolving, entries.Length));
        var resolved = await ResolveAsync(entries, settings, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        progress?.Report(new AnalysisProgress(AnalysisStage.Assessing, entries.Length));
        var report = _engine.Evaluate(CreateContext(entries, settings, resolved));
        Note(report, settings);
        return Result.Success(report);
    }

    private AnalysisContext CreateContext(
        ImmutableArray<CredentialEntry> entries,
        CleanerSettings settings,
        ImmutableDictionary<string, ImmutableArray<string>> resolved) =>
        new(
            entries,
            settings,
            knownTargets.Load(),
            clock.GetUtcNow(),
            [.. resolved.Where(host => host.Value.IsEmpty).Select(host => host.Key)],
            programs.ReadNames())
        {
            Addresses = resolved,
        };

    private async Task<ImmutableDictionary<string, ImmutableArray<string>>> ResolveAsync(
        ImmutableArray<CredentialEntry> entries,
        CleanerSettings settings,
        CancellationToken cancellationToken)
    {
        // Abgeschaltet heißt: keine Netzwerkaktivität.
        var hosts = settings.DisabledRules.Contains(RuleId.Unreachable)
            ? []
            : entries.Select(entry => TargetParser.FindServer(entry.Id)?.Host).OfType<string>().Distinct().ToArray();
        var addresses = await Task.WhenAll(hosts.Select(host => resolver.ResolveAsync(host, cancellationToken)));
        return hosts.Zip(addresses).ToImmutableDictionary(pair => pair.First, pair => pair.Second);
    }

    private void Note(AnalysisReport report, CleanerSettings settings)
    {
        var summary = new AnalysisSummary(
            report.Entries.Length,
            report.Entries.Count(entry => entry.IsPreselected),
            report.Entries.Count(entry => entry.IsHint),
            report.Entries.Count(entry => entry.IsProtected),
            settings.DisabledRules.IsEmpty);
        log.Append(new AuditEntry(clock.GetUtcNow(), AuditAction.Analyzed, null, [], null, summary));
    }
}
