using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Was mit einem Eintrag oder einer Sicherung geschah.</summary>
public enum AuditAction
{
    Deleted,
    Restored,
    Skipped,
}

/// <summary>Eine Zeile des Protokolls. Enthält nie Geheimnisse.</summary>
public sealed record AuditEntry(
    DateTimeOffset Time,
    AuditAction Action,
    CredentialId Entry,
    ImmutableArray<RuleId> Rules,
    ErrorCode? Error);
