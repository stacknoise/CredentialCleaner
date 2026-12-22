using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

public sealed class AuditLog(string dataFolder) : IAuditLog
{
    private readonly JsonList<AuditEntry> _file = new(Path.Combine(dataFolder, StorageFileNames.AuditLog));

    public Result<ImmutableArray<AuditEntry>> Read() => _file.Read();

    public Result<AuditEntry> Append(AuditEntry entry) => _file.Update(entries => entries.Add(entry)).Map(_ => entry);

    public Result<int> RemoveOlderThan(DateTimeOffset limit) =>
        _file.Read().Then(before => _file
            .Update(entries => entries.Where(entry => entry.Time >= limit))
            .Map(after => before.Length - after.Length));
}
