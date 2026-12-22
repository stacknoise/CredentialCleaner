using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Speichert die Einstellungen.</summary>
public interface ISettingsRepository
{
    /// <summary>Ohne gespeicherte Einstellungen gelten die Standardwerte.</summary>
    public Result<CleanerSettings> Load();

    public Result<CleanerSettings> Save(CleanerSettings settings);
}
