using System.Collections.Immutable;
using System.Text;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.Demo;

/// <summary>Speicher im Arbeitsspeicher, nach jedem Start wieder gefüllt.</summary>
internal sealed class DemoCredentialStore : ICredentialStore
{
    /// <summary>Dieser Eintrag lässt sich nicht löschen, damit das Ergebnis auch einen Fehler zeigt.</summary>
    private const string Locked = "git:https://build.altfirma.example";

    private const string SamplePassword = "Beispiel";

    private readonly Dictionary<CredentialId, DateTimeOffset?> _entries =
        DemoEntries.All.ToDictionary(entry => entry.Id, entry => entry.Written);

    public bool CanHold(CredentialType type) => true;

    public Result<ImmutableArray<CredentialEntry>> ReadAll()
    {
        lock (_entries)
        {
            return Result.Success(_entries.Select(pair => Entry(pair.Key, pair.Value)).ToImmutableArray());
        }
    }

    public Result<StoredCredential> Export(CredentialId id)
    {
        lock (_entries)
        {
            return _entries.TryGetValue(id, out var written)
                ? Result.Success(new StoredCredential(Entry(id, written), Secrets(id)))
                : Result.Failure<StoredCredential>(ErrorCode.NotFound);
        }
    }

    public Result<CredentialId> Write(StoredCredential credential)
    {
        lock (_entries)
        {
            _entries[credential.Entry.Id] = DateTimeOffset.Now;
            return Result.Success(credential.Entry.Id);
        }
    }

    public Result<CredentialId> Delete(Removal removal)
    {
        lock (_entries)
        {
            if (removal.Entry.Target == Locked)
            {
                return Result.Failure<CredentialId>(ErrorCode.AccessDenied);
            }

            return _entries.Remove(removal.Entry)
                ? Result.Success(removal.Entry)
                : Result.Failure<CredentialId>(ErrorCode.NotFound);
        }
    }

    private static CredentialEntry Entry(CredentialId id, DateTimeOffset? written) =>
        CredentialEntry.Create(id, written).Match(
            entry => entry,
            error => throw new InvalidOperationException(error.ToString()));

    private static CredentialSecrets Secrets(CredentialId id) =>
        id.Type.Restorability() == Restorability.Full
            ? new CredentialSecrets { Password = Encoding.Unicode.GetBytes(SamplePassword) }
            : new CredentialSecrets();
}
