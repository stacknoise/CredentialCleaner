using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Ort von Sicherungen und Protokoll. Die Einstellungen bleiben immer im Standardordner.</summary>
public sealed class DataFolder(string defaultFolder, string? chosen = null) : IDataFolder
{
    public string Location { get; private set; } = chosen ?? defaultFolder;

    public Result<string> CopyTo(string? folder)
    {
        var target = folder ?? defaultFolder;
        if (IsCurrent(target))
        {
            return Result.Success(target);
        }

        return FileGuard.Run(() => DataFiles(target).Any())
            .Then(occupied => occupied
                ? Result.Failure<string>(ErrorCode.FolderNotEmpty)
                : FileGuard.Run(() => Copy(target)));
    }

    public Result<string> MoveTo(string? folder)
    {
        var target = folder ?? defaultFolder;
        if (IsCurrent(target))
        {
            return Result.Success(target);
        }

        var old = DataFiles(Location).ToList();
        Location = target;
        // Ab hier gilt der neue Ordner. Eine alte Datei, die sich nicht löschen lässt, bleibt liegen.
        old.ForEach(file => FileGuard.Run(() =>
        {
            File.Delete(file);
            return file;
        }));
        return Result.Success(target);
    }

    private bool IsCurrent(string target) =>
        string.Equals(Path.GetFullPath(target), Path.GetFullPath(Location), StringComparison.OrdinalIgnoreCase);

    private string Copy(string target)
    {
        Directory.CreateDirectory(Path.Combine(target, StorageFileNames.BackupFolder));
        foreach (var file in DataFiles(Location))
        {
            File.Copy(file, Path.Combine(target, Path.GetRelativePath(Location, file)));
        }

        return target;
    }

    private static IEnumerable<string> DataFiles(string folder)
    {
        var backups = Path.Combine(folder, StorageFileNames.BackupFolder);
        var lists = new[] { StorageFileNames.AuditLog, StorageFileNames.WrittenDates }
            .Select(name => Path.Combine(folder, name))
            .Where(File.Exists);
        return Directory.Exists(backups)
            ? lists.Concat(Directory.GetFiles(backups, StorageFileNames.BackupPattern))
            : lists;
    }
}
