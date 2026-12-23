using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Art einer protokollierten Aktion.</summary>
public enum AuditAction
{
    Deleted,
    Restored,
    Skipped,
    BackedUp,
    Analyzed,
}

/// <summary>Anlass einer Sicherung.</summary>
public enum BackupReason
{
    Cleanup,
    Replace,
}

/// <summary>Zahlen einer Analyse, ohne Ziele und Benutzernamen.</summary>
public sealed record AnalysisSummary(int Checked, int Suggestions, int Hints, int Protected, bool AllRules);

/// <summary>Umfang einer Sicherung.</summary>
public sealed record BackupSummary(int Entries, int WithoutPassword, BackupReason Reason);

/// <summary>Eine Zeile des Protokolls. Kennwörter stehen nie darin.</summary>
/// <param name="Time">Zeitpunkt der Aktion.</param>
/// <param name="Action">Art der Aktion.</param>
/// <param name="Entry">Betroffener Eintrag, bei Sicherung und Analyse keiner.</param>
/// <param name="Rules">Regeln, die die Aktion begründen.</param>
/// <param name="Error">Grund, falls die Aktion nicht gelang.</param>
/// <param name="Analysis">Nur bei einer Analyse.</param>
/// <param name="Backup">Nur bei einer Sicherung.</param>
public sealed record AuditEntry(
    DateTimeOffset Time,
    AuditAction Action,
    CredentialId? Entry,
    ImmutableArray<RuleId> Rules,
    ErrorCode? Error,
    AnalysisSummary? Analysis = null,
    BackupSummary? Backup = null);
