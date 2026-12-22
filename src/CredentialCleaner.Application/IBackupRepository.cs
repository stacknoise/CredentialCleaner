using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Bewahrt Sicherungen auf.</summary>
public interface IBackupRepository
{
    public Result<Guid> Save(Backup backup);

    public Result<Backup> Load(Guid id);

    /// <summary>Alle lesbaren Sicherungen.</summary>
    public Result<ImmutableArray<Backup>> List();

    public Result<Guid> Delete(Guid id);
}
