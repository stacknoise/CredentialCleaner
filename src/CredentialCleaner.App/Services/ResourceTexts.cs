using CredentialCleaner.App.ViewModels;
using Microsoft.Windows.ApplicationModel.Resources;

namespace CredentialCleaner.App.Services;

/// <summary>Texte aus Resources.resw.</summary>
internal sealed class ResourceTexts : ITexts
{
    private readonly ResourceLoader _resources = new();

    public string Find(string key) => _resources.GetString(key);
}
