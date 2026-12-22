namespace CredentialCleaner.Storage;

/// <summary>Namen der Dateien im Datenordner.</summary>
internal static class StorageFileNames
{
    public const string Settings = "settings.json";
    public const string AuditLog = "audit-log.json";
    public const string WrittenDates = "written-dates.json";
    public const string BackupFolder = "backups";
    public const string BackupPrefix = "backup-";
    public const string BackupExtension = ".json";
    public const string BackupPattern = BackupPrefix + "*" + BackupExtension;
    public const string TemporaryExtension = ".tmp";
}
