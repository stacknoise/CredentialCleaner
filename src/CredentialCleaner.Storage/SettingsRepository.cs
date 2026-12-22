using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

public sealed class SettingsRepository(string dataFolder) : ISettingsRepository
{
    private readonly JsonFileStore<CleanerSettings> _file = new(Path.Combine(dataFolder, StorageFileNames.Settings));

    public Result<CleanerSettings> Load() => _file.ReadOr(new CleanerSettings());

    public Result<CleanerSettings> Save(CleanerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return _file.Write(settings);
    }
}
