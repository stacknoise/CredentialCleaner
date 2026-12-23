using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Zustände der Übersicht.</summary>
public enum OverviewState
{
    Welcome,
    Running,
    Result,
    Empty,
    Failed,
}

public sealed partial class OverviewViewModel(
    Session session,
    AnalysisRunner runner,
    ListBackups backups,
    ITexts texts,
    INavigator navigator) : ObservableObject
{
    private const string Checked = "Overview_Checked";
    private const string NotYet = "Overview_NotYet";
    private const string Review = "Overview_Review";
    private const string LastBackup = "Overview_LastBackup";
    private const string NoBackup = "Overview_NoBackup";
    private const string RuleHelp = "RuleHelp_";

    public OverviewState State => runner.IsRunning
        ? OverviewState.Running
        : (runner.Error, session.Report) switch
        {
            (not null, _) => OverviewState.Failed,
            (_, null) => OverviewState.Welcome,
            (_, { Entries.IsEmpty: true }) => OverviewState.Empty,
            _ => OverviewState.Result,
        };

    public bool IsWelcome => State is OverviewState.Welcome;

    public bool IsRunning => State is OverviewState.Running;

    public bool HasResult => State is OverviewState.Result;

    public bool IsStoreEmpty => State is OverviewState.Empty;

    public bool HasFailed => State is OverviewState.Failed;

    public OverviewSummary Summary { get; private set; } = OverviewSummary.Empty;

    public bool HasSuggestions => HasResult && Summary.Suggestions > default(int);

    public bool NothingToClean => HasResult && !HasSuggestions;

    public string Subtitle => session.Report is null
        ? texts.Find(NotYet)
        : texts.Format(Checked, session.AnalyzedAt.DateTime, Summary.Total);

    public string ReviewLabel => texts.Format(Review, Summary.Suggestions);

    public IList<RuleLine> Rules { get; private set; } = [];

    public IList<AnalysisStep> Steps => AnalysisSteps.Create(runner.Progress, texts);

    public string Failure => runner.Error is { } error ? new EntryTexts(texts).ErrorText(error) : string.Empty;

    [ObservableProperty]
    public partial string BackupNote { get; private set; } = string.Empty;

    /// <summary>Solange die Seite sichtbar ist, folgt sie der Analyse.</summary>
    public async Task ActivateAsync()
    {
        runner.Changed += OnRunnerChanged;
        Refresh();
        var list = await session.Settings.Match(
            settings => Task.Run(() => backups.ExecuteAsync(settings, CancellationToken.None)),
            error => Task.FromResult(Result.Failure<System.Collections.Immutable.ImmutableArray<BackupOverview>>(error)));
        BackupNote = list.Match(
            found => found.IsEmpty
                ? texts.Find(NoBackup)
                : texts.Format(LastBackup, found[default].Created.LocalDateTime),
            _ => string.Empty);
    }

    public void Deactivate() => runner.Changed -= OnRunnerChanged;

    public Task AnalyzeAsync() => runner.StartAsync();

    public void Cancel() => runner.Cancel();

    public void ReviewSuggestions() => navigator.Show(PageId.Entries);

    public void OpenSettings() => navigator.Show(PageId.Settings);

    private void OnRunnerChanged(object? sender, EventArgs e) => Refresh();

    private void Refresh()
    {
        var report = session.Report;
        Summary = report is null ? OverviewSummary.Empty : OverviewSummary.From(report, texts);
        Rules = report is null ? [] : [.. Enum.GetValues<RuleId>().Select(rule => Line(rule, report))];
        OnPropertyChanged(string.Empty);
    }

    private RuleLine Line(RuleId rule, AnalysisReport report) =>
        new(
            rule,
            new EntryTexts(texts).RuleName(rule),
            texts.Find(RuleHelp + rule),
            report.Entries.Count(entry => entry.Findings.Any(finding => finding.Rule == rule)),
            Open);

    private void Open(RuleId rule)
    {
        session.RequestedRule = rule;
        navigator.Show(PageId.Entries);
    }
}
