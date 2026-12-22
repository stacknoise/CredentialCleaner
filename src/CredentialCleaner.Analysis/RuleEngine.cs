using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Wendet die eingeschalteten Regeln auf alle ungeschützten Einträge an.</summary>
public sealed class RuleEngine(ImmutableArray<ICleanupRule> rules)
{
    public static RuleEngine CreateDefault() =>
        new([new OutdatedRule(), new UnreachableRule(), new DuplicateRule(), new OrphanedRule()]);

    public AnalysisReport Evaluate(AnalysisContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var guarded = context.Entries
            .Where(entry => ProtectionPolicy.IsProtected(entry, context.Settings, context.KnownTargets))
            .ToImmutableHashSet();
        var candidates = context with { Entries = context.Entries.RemoveAll(guarded.Contains) };
        var findings = rules
            .Where(rule => !context.Settings.DisabledRules.Contains(rule.Id))
            .SelectMany(rule => rule.Evaluate(candidates))
            .ToLookup(finding => finding.Entry);
        return new AnalysisReport(
        [
            .. context.Entries.Select(entry =>
                new AssessedEntry(entry, guarded.Contains(entry), [.. findings[entry.Id]])),
        ]);
    }
}
