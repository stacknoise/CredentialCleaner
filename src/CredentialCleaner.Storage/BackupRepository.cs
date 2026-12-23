using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Eine Datei je Sicherung.</summary>
public sealed class BackupRepository(DataFolder folder) : IBackupRepository
{
    public BackupRepository(string folder)
        : this(new DataFolder(folder))
    {
    }

    private string Backups => Path.Combine(folder.Location, StorageFileNames.BackupFolder);

    public Result<Guid> Save(Backup backup)
    {
        ArgumentNullException.ThrowIfNull(backup);
        return Open(backup.Id).Write(backup).Map(saved => saved.Id);
    }

    public Result<Backup> Load(Guid id) =>
        Open(id).Exists ? Read(PathOf(id)) : Result.Failure<Backup>(ErrorCode.NotFound);

    /// <summary>Eine beschädigte Datei fehlt in der Liste, bleibt aber liegen.</summary>
    public Result<ImmutableArray<Backup>> List() =>
        FileGuard.Run(() => Directory.Exists(Backups)
            ? Directory.GetFiles(Backups, StorageFileNames.BackupPattern)
                .SelectMany(file => Read(file)
                    .Match(backup => ImmutableArray.Create(backup), _ => []))
                .ToImmutableArray()
            : []);

    public Result<Guid> Delete(Guid id) =>
        Open(id).Exists
            ? FileGuard.Run(() =>
            {
                File.Delete(PathOf(id));
                return id;
            })
            : Result.Failure<Guid>(ErrorCode.NotFound);

    /// <summary>Gültiges JSON mit fehlenden Feldern ist ebenso beschädigt wie ungültiges.</summary>
    private static Result<Backup> Read(string path) =>
        new JsonFileStore<Backup>(path).Read().Then(backup => IsComplete(backup)
            ? Result.Success(backup)
            : Result.Failure<Backup>(ErrorCode.StorageFailed));

    private static bool IsComplete(Backup backup) =>
        !backup.Entries.IsDefault
            && backup.Entries.All(entry => entry?.Id?.Target is not null && entry.Payload is not null);

    private JsonFileStore<Backup> Open(Guid id) => new(PathOf(id));

    private string PathOf(Guid id) =>
        Path.Combine(Backups, StorageFileNames.BackupPrefix + id + StorageFileNames.BackupExtension);
}
