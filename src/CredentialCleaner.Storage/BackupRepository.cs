using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Eine Datei je Sicherung.</summary>
public sealed class BackupRepository(string dataFolder) : IBackupRepository
{
    private readonly string _folder = Path.Combine(dataFolder, StorageFileNames.BackupFolder);

    public Result<Guid> Save(Backup backup)
    {
        ArgumentNullException.ThrowIfNull(backup);
        return Open(backup.Id).Write(backup).Map(saved => saved.Id);
    }

    public Result<Backup> Load(Guid id) =>
        Open(id).Exists ? Open(id).Read() : Result.Failure<Backup>(ErrorCode.NotFound);

    /// <summary>Eine beschädigte Datei fehlt in der Liste, bleibt aber liegen.</summary>
    public Result<ImmutableArray<Backup>> List() =>
        FileGuard.Run(() => Directory.Exists(_folder)
            ? Directory.GetFiles(_folder, StorageFileNames.BackupPattern)
                .SelectMany(file => new JsonFileStore<Backup>(file).Read()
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

    private JsonFileStore<Backup> Open(Guid id) => new(PathOf(id));

    private string PathOf(Guid id) =>
        Path.Combine(_folder, StorageFileNames.BackupPrefix + id + StorageFileNames.BackupExtension);
}
