using System.Collections.Immutable;
using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

public sealed class AuditLogViewModel(
    Session session,
    ReadAuditLog read,
    ExportAuditLog export,
    IDataFolder folder,
    IFileDialogs dialogs,
    ITexts texts) : ObservableObject
{
    private const string FilterPrefix = "AuditFilter_";
    private const string ExportName = "Audit_ExportName";
    private const string Exported = "Audit_Exported";
    private const string Location = "Audit_Location";
    private const string LocationLasting = "Audit_LocationLasting";

    private ImmutableArray<AuditEntry> _lines = [];
    private AuditFilter _filter;

    public Table Table { get; private set; } = Table.Empty;

    public IList<FilterOption> Options { get; private set; } = [];

    public bool IsEmpty { get; private set; }

    public bool HasLines => !_lines.IsEmpty;

    public string Status { get; private set; } = string.Empty;

    public bool HasStatus => Status.Length > default(int);

    public string Footer => session.Settings.Match(
        settings => settings.RetentionDays > default(int)
            ? texts.Format(Location, folder.Location, settings.RetentionDays)
            : texts.Format(LocationLasting, folder.Location),
        _ => string.Empty);

    public async Task LoadAsync()
    {
        var result = await Task.Run(() => read.ExecuteAsync(CancellationToken.None));
        _lines = result.Match(lines => lines, _ => []);
        Status = result.Match(_ => string.Empty, ErrorText);
        IsEmpty = result.IsSuccess && _lines.IsEmpty;
        Refresh();
    }

    public async Task ExportAsync()
    {
        if (await dialogs.PickExportFileAsync(texts.Find(ExportName)) is not { } path)
        {
            return;
        }

        var result = await export.ExecuteAsync(path, CancellationToken.None);
        Status = result.Match(file => texts.Format(Exported, file), ErrorText);
        OnPropertyChanged(string.Empty);
    }

    private string ErrorText(ErrorCode error) => new EntryTexts(texts).ErrorText(error);

    private void Refresh()
    {
        var rows = new AuditRows(texts);
        Table = session.Arrange(TableKind.AuditLog, new Table(
            rows.Columns,
            [.. _lines.Where(line => AuditRows.Matches(line, _filter)).Select(rows.Create)]));
        Options = Filters.Create(
            _filter,
            filter => texts.Find(FilterPrefix + filter),
            filter => _lines.Count(line => AuditRows.Matches(line, filter)),
            Pick);
        OnPropertyChanged(string.Empty);
    }

    private void Pick(AuditFilter filter)
    {
        _filter = filter;
        Refresh();
    }
}
