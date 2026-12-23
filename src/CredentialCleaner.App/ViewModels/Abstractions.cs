using System.Globalization;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Seiten der App.</summary>
public enum PageId
{
    Overview,
    Entries,
    Cleanup,
    Backups,
    AuditLog,
    Settings,
    About,
}

/// <summary>Texte der Oberfläche aus den Ressourcen.</summary>
public interface ITexts
{
    public string Find(string key);
}

/// <summary>Wechselt die angezeigte Seite.</summary>
public interface INavigator
{
    public void Show(PageId page);
}

/// <summary>Dialoge von Windows zur Auswahl von Dateien und Ordnern.</summary>
public interface IFileDialogs
{
    public Task<string?> PickExportFileAsync(string suggestedName);

    public Task<string?> PickFolderAsync();
}

/// <summary>Setzt das gewählte Theme sofort um.</summary>
public interface IAppearance
{
    public void Apply(ThemeChoice choice);
}

public static class TextExtensions
{
    public static string Format(this ITexts texts, string key, params object[] values)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return string.Format(CultureInfo.CurrentCulture, texts.Find(key), values);
    }

    /// <summary>Wählt zwischen Einzahl und Mehrzahl.</summary>
    public static string Count(this ITexts texts, string oneKey, string manyKey, int count) =>
        texts.Format(count == PluralLimit ? oneKey : manyKey, count);

    private const int PluralLimit = 1;
}
