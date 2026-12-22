using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Eine Regel als reine Funktion.</summary>
public interface ICleanupRule
{
    public RuleId Id { get; }

    public IEnumerable<Finding> Evaluate(AnalysisContext context);
}
