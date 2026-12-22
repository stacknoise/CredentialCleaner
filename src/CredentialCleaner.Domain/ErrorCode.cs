namespace CredentialCleaner.Domain;

/// <summary>Erwartbare Fehler, die ein Aufrufer behandeln muss.</summary>
public enum ErrorCode
{
    NotFound,
    AccessDenied,
    InvalidEntry,
    StoreUnavailable,
    StorageFailed,
    ProtectionFailed,
    BackupMismatch,
    ProtectedEntry,
    EntryChanged,
}
