using System.Collections.Immutable;
using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

public sealed partial class AboutViewModel(ListThirdPartyNotices list, ITexts texts, string version)
    : ObservableObject
{
    private const string VersionPattern = "About_Version";
    private const string Heading = "About_Heading";
    private const string MetaSeparator = " · ";
    private const string LineBreak = "\n\n";

    private ImmutableArray<ThirdPartyNotice> _all = [];

    public string Version => texts.Format(VersionPattern, version);

    public string ComponentsTitle => texts.Format(Heading, _all.Length);

    [ObservableProperty]
    public partial string Search { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Meta), nameof(Text), nameof(SelectedName), nameof(SelectedUrl))]
    public partial ThirdPartyNotice? Selected { get; set; }

    public IList<ThirdPartyNotice> Items =>
        [.. _all.Where(notice => notice.Name.Contains(Search, StringComparison.CurrentCultureIgnoreCase))];

    public bool HasNoMatch => !_all.IsEmpty && Items.Count == default;

    public string Failure { get; private set; } = string.Empty;

    public bool HasFailed => Failure.Length > default(int);

    public string SelectedName => Selected?.Name ?? string.Empty;

    public string SelectedUrl => Selected?.Url ?? string.Empty;

    public string Meta => Selected is null
        ? string.Empty
        : string.Join(MetaSeparator, new[] { Selected.Version, Selected.License, Selected.Copyright }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

    public string Text => Selected is null
        ? string.Empty
        : string.Join(LineBreak, new[] { Selected.LicenseText, Selected.NoticeText }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

    public async Task LoadAsync()
    {
        var result = await list.ExecuteAsync(CancellationToken.None);
        _all = result.Match(notices => notices, _ => []);
        Failure = result.Match(_ => string.Empty, new EntryTexts(texts).ErrorText);
        Selected = _all.FirstOrDefault();
        OnPropertyChanged(string.Empty);
    }

    partial void OnSearchChanged(string value)
    {
        OnPropertyChanged(nameof(Items));
        OnPropertyChanged(nameof(HasNoMatch));
    }
}
