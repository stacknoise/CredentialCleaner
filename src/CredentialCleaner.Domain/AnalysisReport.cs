using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Ein Eintrag mit dem Ergebnis der Analyse.</summary>
public sealed record AssessedEntry(CredentialEntry Entry, bool IsProtected, ImmutableArray<Finding> Findings)
{
    public bool IsPreselected => Findings.Any(finding => finding.IsPreselected);

    /// <summary>Befunde ohne Vorauswahl sind nur ein Hinweis.</summary>
    public bool IsHint => !IsPreselected && !Findings.IsEmpty;
}

/// <summary>Ergebnis einer Analyse, ein Element je Eintrag.</summary>
public sealed record AnalysisReport(ImmutableArray<AssessedEntry> Entries);
