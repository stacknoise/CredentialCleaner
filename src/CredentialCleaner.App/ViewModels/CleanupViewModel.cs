using System.Collections.Immutable;
using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Schritte der Bereinigung.</summary>
public enum CleanupState
{
    Empty,
    Confirm,
    Done,
    Aborted,
}

public sealed partial class CleanupViewModel : ObservableObject
{
    private readonly Session _session;
    private readonly CleanUpCredentials _cleanUp;
    private readonly ITexts _texts;
    private readonly INavigator _navigator;

    public CleanupViewModel(Session session, CleanUpCredentials cleanUp, ITexts texts, INavigator navigator)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
        _cleanUp = cleanUp;
        _texts = texts;
        _navigator = navigator;
        Selection = [.. session.Report?.Entries.Where(entry => session.Selection.Contains(entry.Entry.Id)) ?? []];
        CreateBackup = session.Settings.Match(settings => settings.PreselectBackup, _ => true);
        State = Selection.IsEmpty ? CleanupState.Empty : CleanupState.Confirm;
        Table = session.Arrange(TableKind.Confirmation, new CleanupTables(texts).Confirm(Selection));
    }

    public ImmutableArray<AssessedEntry> Selection { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowNoBackupWarning))]
    public partial bool CreateBackup { get; set; }

    [ObservableProperty]
    public partial bool IsBusy { get; private set; }

    public CleanupState State { get; private set; }

    public Table Table { get; private set; }

    public CleanupSummary Summary { get; private set; } = CleanupSummary.Empty;

    public string Failure { get; private set; } = string.Empty;

    public bool IsEmpty => State is CleanupState.Empty;

    public bool IsConfirming => State is CleanupState.Confirm;

    public bool IsDone => State is CleanupState.Done;

    public bool IsAborted => State is CleanupState.Aborted;

    public bool ShowNoBackupWarning => !CreateBackup;

    public CleanupTexts Words => new(_texts, Selection);

    public async Task RemoveAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        var request = _session.Settings.Map(settings => new CleanupRequest(Selection, settings, CreateBackup));
        var result = await request.Match(
            value => _session.ExclusiveAsync(() => _cleanUp.ExecuteAsync(value, CancellationToken.None)),
            error => Task.FromResult(Result.Failure<CleanupReport>(error)));
        result.Match(Finish, Abort);
        IsBusy = false;
        OnPropertyChanged(string.Empty);
    }

    public void BackToEntries() => _navigator.Show(PageId.Entries);

    public void OpenBackups() => _navigator.Show(PageId.Backups);

    public void OpenOverview() => _navigator.Show(PageId.Overview);

    public void OpenAuditLog() => _navigator.Show(PageId.AuditLog);

    private bool Finish(CleanupReport report)
    {
        State = CleanupState.Done;
        Table = _session.Arrange(
            TableKind.Removal,
            new CleanupTables(_texts).Result(report.Outcomes, report.BackupId is not null));
        Summary = CleanupSummary.From(report, _texts);
        _session.Remove(report.Outcomes.Where(outcome => outcome.Error is null)
            .Select(outcome => outcome.Entry)
            .ToHashSet());
        return true;
    }

    private bool Abort(ErrorCode error)
    {
        State = CleanupState.Aborted;
        Failure = new EntryTexts(_texts).ErrorText(error);
        return false;
    }
}
