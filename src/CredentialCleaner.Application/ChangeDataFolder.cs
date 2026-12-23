using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Zieht Sicherungen und Protokoll in einen anderen Ordner um.</summary>
public sealed class ChangeDataFolder(IDataFolder data, ISettingsRepository settings)
{
    /// <param name="folder">Neuer Ordner, null steht für den Standardordner.</param>
    /// <param name="cancellationToken">Abbruch vor Beginn.</param>
    public Task<Result<CleanerSettings>> ExecuteAsync(string? folder, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Erst kopieren, dann merken, dann am alten Ort löschen: Bei einem Fehler bleibt alles auffindbar.
        return Task.FromResult(data.CopyTo(folder)
            .Then(_ => settings.Load())
            .Then(current => settings.Save(current with { DataFolder = folder }))
            .Then(saved => data.MoveTo(folder).Map(_ => saved)));
    }
}
