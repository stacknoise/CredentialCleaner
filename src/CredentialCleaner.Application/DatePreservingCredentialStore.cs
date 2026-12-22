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

    public Result<ImmutableArray<CredentialEntry>> ReadAll()
    {
        var adjust = Adjustment();
        return inner.ReadAll().Map(entries => entries.Select(adjust).ToImmutableArray());
    }

    public Result<StoredCredential> Export(CredentialId id)
    {
        var adjust = Adjustment();
        return inner.Export(id).Map(credential => credential with { Entry = adjust(credential.Entry) });
    }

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

    /// <summary>
    /// Sind die gemerkten Daten unlesbar, blockiert das weder Sicherung noch Wiederherstellung. Kein Datum
    /// gilt dann als verlässlich: Ohne Datum wird nichts als veraltet gemeldet oder als Duplikat vorausgewählt.
    /// </summary>
    private Func<CredentialEntry, CredentialEntry> Adjustment() =>
        dates.Read().Match<Func<CredentialEntry, CredentialEntry>>(
            known => entry => Restore(entry, known),
            _ => entry => Redate(entry, original: null));

    private static CredentialEntry Restore(CredentialEntry entry, ImmutableArray<WrittenDate> known) =>
        known.LastOrDefault(date => date.Entry == entry.Id && date.Written == entry.LastWritten) is { } match
            ? Redate(entry, match.Original)
            : entry;

    private static CredentialEntry Redate(CredentialEntry entry, DateTimeOffset? original) =>
        CredentialEntry.Create(entry.Id, original).Match(dated => dated, _ => entry);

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
