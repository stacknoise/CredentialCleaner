using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Filter des Protokolls.</summary>
public enum AuditFilter
{
    All,
    Removed,
    Restored,
    Backup,
    Analysis,
}

/// <summary>Tabelle des Protokolls.</summary>
public sealed class AuditRows(ITexts texts)
{
    private const double TimeWeight = 1.3;
    private const double ActionWeight = 1.6;
    private const double TargetWeight = 2.8;
    private const double RuleWeight = 1.4;
    private const double ResultWeight = 1.8;
    private const string ActionPrefix = "Action_";
    private const string TimePattern = "Format_Time";
    private const string RuleSeparator = ", ";
    private const string Succeeded = "Audit_Succeeded";
    private const string Completed = "Audit_Completed";
    private const string NotRemoved = "Action_NotDeleted";
    private const string AllRules = "Audit_AllRules";
    private const string SomeRules = "Audit_SomeRules";
    private const string AnalysisScope = "Audit_AnalysisScope";
    private const string BackupScope = "Audit_BackupScope";
    private const string ReasonPrefix = "BackupReason_";

    private readonly EntryTexts _entry = new(texts);

    public IList<TableColumn> Columns =>
    [
        new(texts.Find(CommonKeys.Time), TimeWeight),
        new(texts.Find(CommonKeys.Action), ActionWeight),
        new(texts.Find(CommonKeys.TargetOrScope), TargetWeight),
        new(texts.Find(CommonKeys.Rule), RuleWeight),
        new(texts.Find(CommonKeys.Result), ResultWeight),
    ];

    public static bool Matches(AuditEntry line, AuditFilter filter)
    {
        ArgumentNullException.ThrowIfNull(line);
        return filter switch
        {
            AuditFilter.All => true,
            AuditFilter.Removed => line is { Action: AuditAction.Deleted, Error: null },
            AuditFilter.Restored => line.Action is AuditAction.Restored,
            AuditFilter.Backup => line.Action is AuditAction.BackedUp,
            _ => line.Action is AuditAction.Analyzed,
        };
    }

    public TableRow Create(AuditEntry line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var result = line.Error is { } error
            ? _entry.ErrorText(error)
            : texts.Find(line.Action is AuditAction.Analyzed ? Completed : Succeeded);
        return new TableRow
        {
            Cells =
            [
                new(TimeWeight) { Text = Moment(line), SortKey = line.Time.UtcTicks },
                new(ActionWeight) { Text = texts.Find(ActionKey(line)) },
                new(TargetWeight) { Text = What(line), IsStrong = true },
                new(RuleWeight) { Text = Why(line) },
                new(ResultWeight) { Text = result },
            ],
        };
    }

    private string Moment(AuditEntry line) => texts.Format(TimePattern, line.Time.LocalDateTime);

    private static string ActionKey(AuditEntry line) =>
        line is { Action: AuditAction.Deleted, Error: not null } ? NotRemoved : ActionPrefix + line.Action;

    private string What(AuditEntry line) =>
        line switch
        {
            { Analysis: { } run } => texts.Format(AnalysisScope, run.Checked, run.Suggestions, run.Hints, run.Protected),
            { Backup: { } backup } => texts.Format(BackupScope, backup.Entries, backup.WithoutPassword),
            _ => line.Entry?.Target ?? string.Empty,
        };

    private string Why(AuditEntry line) =>
        line switch
        {
            { Analysis: { } run } => texts.Find(run.AllRules ? AllRules : SomeRules),
            { Backup: { } backup } => texts.Find(ReasonPrefix + backup.Reason),
            _ => string.Join(RuleSeparator, line.Rules.Select(_entry.RuleName)),
        };
}
