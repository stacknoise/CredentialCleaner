using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

public sealed class AuditLog(DataFolder folder) : IAuditLog
{
    public AuditLog(string folder)
        : this(new DataFolder(folder))
    {
    }

    private JsonList<AuditEntry> Lines => new(Path.Combine(folder.Location, StorageFileNames.AuditLog));

    public Result<ImmutableArray<AuditEntry>> Read() => Lines.Read();

    public Result<AuditEntry> Append(AuditEntry entry) => Lines.Update(entries => entries.Add(entry)).Map(_ => entry);

    public Result<int> RemoveOlderThan(DateTimeOffset limit) =>
        Lines.Read().Then(before => Lines
            .Update(entries => entries.Where(entry => entry.Time >= limit))
            .Map(after => before.Length - after.Length));
}
