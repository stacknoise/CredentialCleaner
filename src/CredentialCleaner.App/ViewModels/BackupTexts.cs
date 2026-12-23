using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Sätze der Seite Sicherungen.</summary>
public sealed class BackupTexts(ITexts texts, BackupOverview? backup, int selected)
{
    private const string Heading = "Backups_Heading";
    private const string Expiring = "Backups_Expiring";
    private const string Lasting = "Backups_Lasting";
    private const string NoneSelected = "Backups_NoneSelected";
    private const string OneSelected = "Backups_OneSelected";
    private const string ManySelected = "Backups_ManySelected";

    public string Title => backup is null ? string.Empty : texts.Format(Heading, backup.Created.LocalDateTime);

    public string Info => backup switch
    {
        null => string.Empty,
        { DeletedAfter: { } end } => texts.Format(Expiring, backup.Entries.Length, end.LocalDateTime),
        _ => texts.Format(Lasting, backup.Entries.Length),
    };

    public string Selection =>
        selected == default ? texts.Find(NoneSelected) : texts.Count(OneSelected, ManySelected, selected);

    /// <summary>Hinweis, dass Windows-Einträge ohne Kennwort zurückkommen.</summary>
    public bool HasPartial =>
        backup?.Entries.Any(entry => entry.Id.Type.Restorability() is Restorability.WithoutPassword) ?? false;
}
