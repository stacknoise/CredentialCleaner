using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Ein neuer Stand zu einem Eintrag ersetzt den alten.</summary>
public sealed class WrittenDates(DataFolder folder) : IWrittenDates
{
    public WrittenDates(string folder)
        : this(new DataFolder(folder))
    {
    }

    private JsonList<WrittenDate> Dates => new(Path.Combine(folder.Location, StorageFileNames.WrittenDates));

    public Result<ImmutableArray<WrittenDate>> Read() => Dates.Read();

    public Result<WrittenDate> Record(WrittenDate written)
    {
        ArgumentNullException.ThrowIfNull(written);
        return Dates.Update(known => known.Where(other => other.Entry != written.Entry).Append(written))
            .Map(_ => written);
    }
}
