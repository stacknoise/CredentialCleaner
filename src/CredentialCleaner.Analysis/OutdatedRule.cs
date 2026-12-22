using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Meldet lange unveränderte Einträge, ohne sie vorauszuwählen. Einträge ohne Datum bleiben außen vor.</summary>
public sealed class OutdatedRule : ICleanupRule
{
    public RuleId Id => RuleId.Outdated;

    public IEnumerable<Finding> Evaluate(AnalysisContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var outdatedBefore = context.Now.AddMonths(-context.Settings.OutdatedAfterMonths);
        return context.Entries
            .Where(entry => entry.LastWritten < outdatedBefore)
            .Select(entry => new Finding(entry.Id, Id, IsPreselected: false));
    }
}
