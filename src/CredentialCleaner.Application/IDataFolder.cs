using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Ordner mit Sicherungen und Protokoll.</summary>
public interface IDataFolder
{
    /// <summary>Vollständiger Pfad des benutzten Ordners.</summary>
    public string Location { get; }

    /// <summary>Kopiert die Daten in den neuen Ordner, null steht für den Standardordner.</summary>
    public Result<string> CopyTo(string? folder);

    /// <summary>Benutzt ab jetzt den neuen Ordner und entfernt die Daten am alten Ort.</summary>
    public Result<string> MoveTo(string? folder);
}
