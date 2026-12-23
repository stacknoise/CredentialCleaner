using CredentialCleaner.App.ViewModels;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.Tests;

internal sealed class RecordingNavigator : INavigator
{
    public List<PageId> Shown { get; } = [];

    public void Show(PageId page) => Shown.Add(page);
}

internal sealed class FixedDialogs : IFileDialogs
{
    public string? ExportFile { get; set; }

    public string? Folder { get; set; }

    public Task<string?> PickExportFileAsync(string suggestedName) => Task.FromResult(ExportFile);

    public Task<string?> PickFolderAsync() => Task.FromResult(Folder);
}

internal sealed class RecordingAppearance : IAppearance
{
    public List<ThemeChoice> Applied { get; } = [];

    public void Apply(ThemeChoice choice) => Applied.Add(choice);
}
