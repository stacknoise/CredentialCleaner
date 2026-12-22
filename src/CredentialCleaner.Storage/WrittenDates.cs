using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Ein neuer Stand zu einem Eintrag ersetzt den alten.</summary>
public sealed class WrittenDates(string dataFolder) : IWrittenDates
{
    private readonly JsonList<WrittenDate> _file = new(Path.Combine(dataFolder, StorageFileNames.WrittenDates));

    public Result<ImmutableArray<WrittenDate>> Read() => _file.Read();

    public Result<WrittenDate> Record(WrittenDate written)
    {
        ArgumentNullException.ThrowIfNull(written);
        return _file.Update(known => known.Where(other => other.Entry != written.Entry).Append(written))
            .Map(_ => written);
    }
}
