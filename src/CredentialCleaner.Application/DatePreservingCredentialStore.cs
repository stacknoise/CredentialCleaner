using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>
/// Windows setzt beim Zurückschreiben das Änderungsdatum neu. Ohne das ursprüngliche Datum gälte
/// ein alter Eintrag als frisch, und die Regel „Duplikat“ würde den neueren vorauswählen.
/// </summary>
public sealed class DatePreservingCredentialStore(ICredentialStore inner, IWrittenDates dates) : ICredentialStore
{
    public bool CanHold(CredentialType type) => inner.CanHold(type);

    public Result<ImmutableArray<CredentialEntry>> ReadAll() =>
        inner.ReadAll().Then(entries => dates.Read()
            .Map(known => entries.Select(entry => Restore(entry, known)).ToImmutableArray()));

    public Result<StoredCredential> Export(CredentialId id) =>
        inner.Export(id).Then(credential => dates.Read()
            .Map(known => credential with { Entry = Restore(credential.Entry, known) }));

    public Result<CredentialId> Write(StoredCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return inner.Write(credential).Map(id =>
        {
            Remember(id, credential.Entry.LastWritten);
            return id;
        });
    }

    public Result<CredentialId> Delete(Removal removal) => inner.Delete(removal);

    private static CredentialEntry Restore(CredentialEntry entry, ImmutableArray<WrittenDate> known) =>
        known.LastOrDefault(date => date.Entry == entry.Id && date.Written == entry.LastWritten) is { } match
            ? CredentialEntry.Create(entry.Id, match.Original).Match(restored => restored, _ => entry)
            : entry;

    /// <summary>Scheitert das Merken, ist der Eintrag trotzdem wiederhergestellt, nur mit neuem Datum.</summary>
    private void Remember(CredentialId id, DateTimeOffset? original)
    {
        if (original is not { } before)
        {
            return;
        }

        inner.ReadAll().Map(entries => entries
            .Where(entry => CredentialIdentity.SameSlot(entry.Id, id) && entry.LastWritten is not null)
            .Select(entry => dates.Record(new WrittenDate(entry.Id, entry.LastWritten!.Value, before)))
            .ToImmutableArray());
    }
}
