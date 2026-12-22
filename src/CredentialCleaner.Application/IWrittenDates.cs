using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Ursprüngliches Änderungsdatum eines wiederhergestellten Eintrags.</summary>
/// <param name="Entry">Kennung des Eintrags.</param>
/// <param name="Written">Datum, das Windows beim Zurückschreiben gesetzt hat.</param>
/// <param name="Original">Datum vor dem Löschen.</param>
public sealed record WrittenDate(CredentialId Entry, DateTimeOffset Written, DateTimeOffset Original);

/// <summary>Merkt sich die ursprünglichen Änderungsdaten.</summary>
public interface IWrittenDates
{
    public Result<ImmutableArray<WrittenDate>> Read();

    public Result<WrittenDate> Record(WrittenDate written);
}
