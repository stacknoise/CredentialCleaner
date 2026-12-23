using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Einzige Stelle für die Worte zu Typ, Regel und Fehler eines Eintrags.</summary>
public sealed class EntryTexts(ITexts texts)
{
    private static readonly RuleId[] ByWeight =
        [RuleId.Duplicate, RuleId.Orphaned, RuleId.Outdated, RuleId.Unreachable];

    private static readonly Dictionary<RuleId, BadgeKind> RuleBadges = new()
    {
        [RuleId.Outdated] = BadgeKind.Outdated,
        [RuleId.Unreachable] = BadgeKind.Unreachable,
        [RuleId.Duplicate] = BadgeKind.Duplicate,
        [RuleId.Orphaned] = BadgeKind.Orphaned,
    };

    public static BadgeKind BadgeOf(RuleId rule) => RuleBadges[rule];

    public string TypeName(CredentialType type) => texts.Find(CommonKeys.TypePrefix + type);

    public string RuleName(RuleId rule) => texts.Find(CommonKeys.RulePrefix + rule);

    public string ErrorText(ErrorCode error) => texts.Find(CommonKeys.ErrorPrefix + error);

    public string User(CredentialId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return string.IsNullOrWhiteSpace(id.UserName) ? texts.Find(CommonKeys.NoUserName) : id.UserName;
    }

    /// <summary>Der gewichtigste Befund bestimmt die Farbe, zuerst die vorausgewählten.</summary>
    public (BadgeKind Kind, string Label) Badge(AssessedEntry assessed)
    {
        ArgumentNullException.ThrowIfNull(assessed);
        if (assessed.IsProtected)
        {
            return (BadgeKind.Protected, texts.Find(CommonKeys.BadgeProtected));
        }

        var main = assessed.Findings
            .OrderByDescending(finding => finding.IsPreselected)
            .ThenBy(finding => Array.IndexOf(ByWeight, finding.Rule))
            .FirstOrDefault();
        return main is null
            ? (BadgeKind.Clean, texts.Find(CommonKeys.BadgeClean))
            : (BadgeOf(main.Rule), RuleName(main.Rule));
    }

    public TableCell TargetCell(CredentialId id, double weight)
    {
        ArgumentNullException.ThrowIfNull(id);
        return new TableCell(weight) { Text = id.Target, Detail = User(id), IsStrong = true };
    }

    public static TableCell CheckCell(TableRow row, double weight) => new(weight) { Check = row };
}
