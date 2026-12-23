using System.Collections.Immutable;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

public sealed partial class BackupsViewModel(
    Session session,
    ListBackups list,
    RestoreCredentials restore,
    DeleteBackup delete,
    ITexts texts) : ObservableObject
{
    private const string ChoiceLabel = "Backups_Choice";

    private ImmutableArray<BackupOverview> _backups = [];
    private Dictionary<CredentialId, RestoreOutcome> _outcomes = [];
    private int _index;

    /// <summary>Die Auswahlliste schreibt beim Neufüllen -1 zurück. Das ist keine Wahl.</summary>
    public int SelectedIndex
    {
        get => _index;
        set
        {
            if (value >= default(int) && SetProperty(ref _index, value))
            {
                _outcomes = [];
                Refresh();
            }
        }
    }

    public IList<string> Choices { get; private set; } = [];

    public BackupOverview? Current =>
        SelectedIndex >= default(int) && SelectedIndex < _backups.Length ? _backups[SelectedIndex] : null;

    public BackupTexts Words => new(texts, Current, SelectedRows.Count);

    public Table Table { get; private set; } = Table.Empty;

    public bool HasBackup => Current is not null;

    public bool IsEmpty { get; private set; }

    public string Failure { get; private set; } = string.Empty;

    public bool HasFailed => Failure.Length > default(int);

    public bool CanRestore => SelectedRows.Count > default(int);

    private IList<TableRow> SelectedRows => [.. Table.Rows.Where(row => row.IsSelected)];

    public async Task LoadAsync()
    {
        var result = await session.Settings.Match(
            settings => Task.Run(() => list.ExecuteAsync(settings, CancellationToken.None)),
            error => Task.FromResult(Result.Failure<ImmutableArray<BackupOverview>>(error)));
        Failure = result.Match(_ => Failure, ErrorText);
        Take(result.Match(found => found, _ => []));
        IsEmpty = result.IsSuccess && _backups.IsEmpty;
        Refresh();
    }

    /// <summary>Gewählt bleibt dieselbe Sicherung, auch wenn eine neuere davor einsortiert wird.</summary>
    private void Take(ImmutableArray<BackupOverview> found)
    {
        var chosen = Current?.Id;
        _backups = found;
        Choices = [.. found.Select(backup => texts.Format(ChoiceLabel, backup.Created.LocalDateTime))];
        var kept = found.TakeWhile(backup => backup.Id != chosen).Count();
        _index = kept < found.Length ? kept : default;
    }

    public RestoreViewModel Prepare()
    {
        var chosen = SelectedRows.Select(row => row.Id).ToHashSet();
        return new RestoreViewModel(Current?.Entries.Where(entry => chosen.Contains(entry.Id)) ?? [], texts);
    }

    public async Task RestoreAsync(RestoreViewModel choices)
    {
        ArgumentNullException.ThrowIfNull(choices);
        if (Current is not { } backup || !choices.CanRestore)
        {
            return;
        }

        var request = new RestoreRequest(backup.Id, [.. choices.Choices.Select(choice => choice.ToItem())]);
        var result = await session.ExclusiveAsync(() => restore.ExecuteAsync(request, CancellationToken.None));
        Failure = result.Match(_ => string.Empty, ErrorText);
        _outcomes = result.Match(report => report.Outcomes.ToDictionary(outcome => outcome.Entry), _ => []);
        await LoadAsync();
    }

    public async Task DeleteAsync()
    {
        if (Current is { } backup)
        {
            var result = await session.ExclusiveAsync(() => delete.ExecuteAsync(backup.Id, CancellationToken.None));
            Failure = result.Match(_ => string.Empty, ErrorText);
            _outcomes = [];
            await LoadAsync();
        }
    }

    private string ErrorText(ErrorCode error) => new EntryTexts(texts).ErrorText(error);

    private void Refresh()
    {
        Table = Current is { } backup
            ? session.Arrange(TableKind.Backups, new BackupRows(texts).Create(backup, _outcomes))
            : Table.Empty;
        foreach (var row in Table.Rows)
        {
            row.PropertyChanged += OnRowChanged;
        }

        OnPropertyChanged(string.Empty);
    }

    private void OnRowChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(CanRestore));
        OnPropertyChanged(nameof(Words));
    }
}
