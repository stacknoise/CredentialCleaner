using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace CredentialCleaner.App.Services;

/// <summary>Dateidialoge von Windows für das Hauptfenster.</summary>
internal sealed class FileDialogs(Window window) : IFileDialogs
{
    private const string CsvExtension = ".csv";
    private const string CsvName = "CSV";
    private const string AnyType = "*";

    public async Task<string?> PickExportFileAsync(string suggestedName)
    {
        var picker = new FileSavePicker { SuggestedFileName = suggestedName };
        picker.FileTypeChoices.Add(CsvName, [CsvExtension]);
        Attach(picker);
        return (await picker.PickSaveFileAsync())?.Path;
    }

    public async Task<string?> PickFolderAsync()
    {
        var picker = new FolderPicker();
        picker.FileTypeFilter.Add(AnyType);
        Attach(picker);
        return (await picker.PickSingleFolderAsync())?.Path;
    }

    private void Attach(object picker) =>
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(window));
}
