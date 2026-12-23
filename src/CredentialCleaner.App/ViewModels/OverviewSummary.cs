using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Befunde einer Regel auf der Übersicht.</summary>
public sealed record RuleLine(RuleId Rule, string Title, string Description, int Count, Action<RuleId> Open)
{
    public BadgeKind Badge => EntryTexts.BadgeOf(Rule);

    public void Show() => Open(Rule);
}

/// <summary>Anteil eines Typs an allen Einträgen.</summary>
public sealed record TypeShare(string Label, int Count, double Percent);

/// <summary>Zahlen der Übersicht, berechnet aus dem Ergebnis der Analyse.</summary>
public sealed record OverviewSummary(
    int Total,
    int Suggestions,
    int Clean,
    int Protected,
    IList<TypeShare> Types)
{
    private const string GenericGroup = "TypeGroup_Generic";
    private const string WindowsGroup = "TypeGroup_Windows";
    private const string WebGroup = "TypeGroup_Web";
    private const string CertificateGroup = "TypeGroup_Certificate";
    private const double Whole = 100;

    public static OverviewSummary Empty { get; } = new(default, default, default, default, []);

    public static OverviewSummary From(AnalysisReport report, ITexts texts)
    {
        ArgumentNullException.ThrowIfNull(report);
        var entries = report.Entries;
        var types = entries
            .GroupBy(entry => GroupOf(entry.Entry.Id.Type))
            .OrderByDescending(group => group.Count())
            .Select(group => new TypeShare(texts.Find(group.Key), group.Count(), Whole * group.Count() / entries.Length))
            .ToList();
        return new OverviewSummary(
            entries.Length,
            entries.Count(entry => entry.IsPreselected),
            entries.Count(entry => !entry.IsProtected && entry.Findings.IsEmpty),
            entries.Count(entry => entry.IsProtected),
            types);
    }

    private static string GroupOf(CredentialType type) =>
        type switch
        {
            CredentialType.Web => WebGroup,
            CredentialType.GenericCertificate or CredentialType.DomainCertificate => CertificateGroup,
            CredentialType.Generic => GenericGroup,
            _ => WindowsGroup,
        };
}
