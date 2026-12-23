using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Begründet jeden Vorschlag in einem Satz je Befund.</summary>
public sealed class ReasonTexts(ITexts texts)
{
    private const string Separator = " · ";
    private const string Outdated = "Reason_Outdated";
    private const string Unreachable = "Reason_Unreachable";
    private const string Duplicate = "Reason_Duplicate";
    private const string DuplicateHint = "Reason_DuplicateHint";
    private const string Orphaned = "Reason_Orphaned";
    private const string Kept = "Reason_Kept";
    private const string Protected = "Reason_Protected";
    private const string Clean = "Reason_Clean";

    public string Explain(AssessedEntry assessed, IReadOnlySet<CredentialId> keptTargets)
    {
        ArgumentNullException.ThrowIfNull(assessed);
        ArgumentNullException.ThrowIfNull(keptTargets);
        if (assessed.IsProtected)
        {
            return texts.Find(Protected);
        }

        return assessed.Findings.IsEmpty
            ? texts.Find(keptTargets.Contains(assessed.Entry.Id) ? Kept : Clean)
            : string.Join(Separator, assessed.Findings.Select(finding => Explain(finding, assessed.Entry)));
    }

    private string Explain(Finding finding, CredentialEntry entry) =>
        finding.Rule switch
        {
            RuleId.Outdated => texts.Format(Outdated, entry.LastWritten?.LocalDateTime ?? default),
            RuleId.Unreachable => texts.Find(Unreachable),
            RuleId.Duplicate => texts.Format(
                finding.IsPreselected ? Duplicate : DuplicateHint,
                finding.SameAs?.Target ?? string.Empty),
            _ => texts.Find(Orphaned),
        };
}
