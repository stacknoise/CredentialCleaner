using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Weist auf Server hin, deren Name sich nicht auflösen lässt. Nie vorausgewählt.</summary>
public sealed class UnreachableRule : ICleanupRule
{
    public RuleId Id => RuleId.Unreachable;

    public IEnumerable<Finding> Evaluate(AnalysisContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Entries
            .Where(entry => TargetParser.FindServer(entry.Id) is { } server
                && context.UnresolvedHosts.Contains(server.Host))
            .Select(entry => new Finding(entry.Id, Id, IsPreselected: false));
    }
}
