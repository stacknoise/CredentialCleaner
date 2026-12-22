using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Application;

/// <summary>Kehrt die Bytes um, so ist „verschlüsselt“ vom Klartext zu unterscheiden.</summary>
internal sealed class ReversingProtector : ISecretProtector
{
    public Result<byte[]> Protect(byte[] plain) => Result.Success(plain.Reverse().ToArray());

    public Result<byte[]> Unprotect(byte[] encrypted) => Result.Success(encrypted.Reverse().ToArray());
}

internal sealed class InMemoryBackups : IBackupRepository
{
    public Dictionary<Guid, Backup> Saved { get; } = [];

    /// <summary>So kommt eine Sicherung zurück, ohne Eingriff unverändert.</summary>
    public Func<Backup, Backup> OnLoad { get; set; } = backup => backup;

    public ErrorCode? SaveError { get; set; }

    public Result<Guid> Save(Backup backup)
    {
        if (SaveError is { } error)
        {
            return Result.Failure<Guid>(error);
        }

        Saved[backup.Id] = backup;
        return Result.Success(backup.Id);
    }

    public Result<Backup> Load(Guid id) =>
        Saved.TryGetValue(id, out var backup)
            ? Result.Success(OnLoad(backup))
            : Result.Failure<Backup>(ErrorCode.NotFound);

    public Result<ImmutableArray<Backup>> List() => Result.Success(Saved.Values.ToImmutableArray());

    public Result<Guid> Delete(Guid id) =>
        Saved.Remove(id) ? Result.Success(id) : Result.Failure<Guid>(ErrorCode.NotFound);
}

internal sealed class InMemoryAuditLog : IAuditLog
{
    public List<AuditEntry> Lines { get; } = [];

    public ErrorCode? ReadError { get; set; }

    public Result<ImmutableArray<AuditEntry>> Read() =>
        ReadError is { } error
            ? Result.Failure<ImmutableArray<AuditEntry>>(error)
            : Result.Success(Lines.ToImmutableArray());

    public Result<AuditEntry> Append(AuditEntry entry)
    {
        Lines.Add(entry);
        return Result.Success(entry);
    }

    public Result<int> RemoveOlderThan(DateTimeOffset limit) =>
        Result.Success(Lines.RemoveAll(line => line.Time < limit));
}

internal sealed class InMemoryDates : IWrittenDates
{
    private readonly List<WrittenDate> _known = [];

    public ErrorCode? ReadError { get; set; }

    public Result<ImmutableArray<WrittenDate>> Read() =>
        ReadError is { } error
            ? Result.Failure<ImmutableArray<WrittenDate>>(error)
            : Result.Success(_known.ToImmutableArray());

    public Result<WrittenDate> Record(WrittenDate written)
    {
        _known.Add(written);
        return Result.Success(written);
    }
}
