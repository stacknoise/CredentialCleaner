namespace CredentialCleaner.Domain;

/// <summary>Die vier Regeln der Analyse.</summary>
public enum RuleId
{
    Outdated,
    Unreachable,
    Duplicate,
    Orphaned,
}
