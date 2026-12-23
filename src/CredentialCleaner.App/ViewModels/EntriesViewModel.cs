using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

public sealed partial class EntriesViewModel : ObservableObject
{
    private const string FilterPrefix = "Filter_";
    private const string OneSelected = "Entries_OneSelected";
    private const string ManySelected = "Entries_ManySelected";
    private const string Shown = "Entries_Shown";

    private readonly Session _session;
    private readonly ITexts _texts;
    private readonly INavigator _navigator;
    private readonly EntryRows _rows;
    private EntryFilter _filter;

    public EntriesViewModel(Session session, ITexts texts, INavigator navigator)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
        _texts = texts;
        _navigator = navigator;
        _rows = new EntryRows(texts);
        _filter = Enum.TryParse<EntryFilter>(session.RequestedRule?.ToString(), out var requested)
            ? requested
            : EntryFilter.All;
        session.RequestedRule = null;
        Refresh();
    }

    [ObservableProperty]
    public partial string Search { get; set; } = string.Empty;

    public Table Table { get; private set; } = Table.Empty;

    public IList<FilterOption> Options { get; private set; } = [];

    public bool IsNotAnalyzed => _session.Report is null;

    public bool IsStoreEmpty => _session.Report is { Entries.IsEmpty: true };

    public bool HasEntries => _session.Report is { Entries.IsEmpty: false };

    public bool HasNoMatch => HasEntries && Table.IsEmpty;

    public bool HasRows => HasEntries && !Table.IsEmpty;

    public string SelectionLabel => _texts.Count(OneSelected, ManySelected, _session.Selection.Count);

    public string ShownLabel => _texts.Format(Shown, Table.Rows.Count, _session.Report?.Entries.Length ?? default);

    public bool CanReview => _session.Selection.Count > default(int);

    public void ClearSelection() => Select([]);

    public void SelectSuggestions() =>
        Select(_session.Report?.Entries.Where(entry => entry.IsPreselected).Select(entry => entry.Entry.Id) ?? []);

    public void ResetFilter()
    {
        _filter = EntryFilter.All;
        Search = string.Empty;
        Refresh();
    }

    public void Review() => _navigator.Show(PageId.Cleanup);

    public void OpenOverview() => _navigator.Show(PageId.Overview);

    partial void OnSearchChanged(string value) => Refresh();

    private void Select(IEnumerable<CredentialId> entries)
    {
        var chosen = entries.ToList();
        _session.Selection.Clear();
        _session.Selection.UnionWith(chosen);
        _session.Notify();
        Refresh();
    }

    private void Refresh()
    {
        var entries = _session.Report?.Entries ?? [];
        var kept = entries.SelectMany(entry => entry.Findings)
            .Where(finding => finding.IsPreselected)
            .Select(finding => finding.SameAs)
            .OfType<CredentialId>()
            .ToHashSet();
        Table = _session.Arrange(TableKind.Entries, new Table(_rows.Columns, [.. entries
            .Where(entry => EntryRows.Matches(entry, _filter, Search))
            .Select(entry => Watch(_rows.Create(entry, kept, _session.Selection.Contains(entry.Entry.Id))))]));
        Options = Filters.Create(
            _filter,
            filter => _texts.Find(FilterPrefix + filter),
            filter => entries.Count(entry => EntryRows.Matches(entry, filter, string.Empty)),
            Pick);
        OnPropertyChanged(string.Empty);
    }

    private void Pick(EntryFilter filter)
    {
        _filter = filter;
        Refresh();
    }

    private TableRow Watch(TableRow row)
    {
        row.PropertyChanged += OnRowChanged;
        return row;
    }

    private void OnRowChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is TableRow { Id: { } id } row && e.PropertyName == nameof(TableRow.IsSelected))
        {
            _ = row.IsSelected ? _session.Selection.Add(id) : _session.Selection.Remove(id);
            _session.Notify();
            OnPropertyChanged(nameof(SelectionLabel));
            OnPropertyChanged(nameof(CanReview));
        }
    }
}
