using System.Collections.Immutable;
using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Auswahl zum Löschen. Die Sicherung entfällt nur, wenn der Benutzer sie nach einer Warnung abwählt.</summary>
public sealed record CleanupRequest(
    ImmutableArray<AssessedEntry> Selection,
    CleanerSettings Settings,
    bool CreateBackup = true);

/// <summary>Ergebnis je Eintrag. Ohne <paramref name="Error"/> ist der Eintrag gelöscht.</summary>
public sealed record CleanupOutcome(CredentialId Entry, ErrorCode? Error, bool IsSkipped = false);

public sealed record CleanupReport(Guid? BackupId, ImmutableArray<CleanupOutcome> Outcomes);

/// <summary>Prüft die Auswahl, sichert, löscht einzeln.</summary>
public sealed class CleanUpCredentials(
    ICredentialStore store,
    BackupWriter backupWriter,
    IAuditLog log,
    IKnownTargetsSource knownTargets,
    TimeProvider clock)
{
    public Task<Result<CleanupReport>> ExecuteAsync(CleanupRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(log.Read().Then(_ => store.ReadAll()).Then(current => Run(request, current)));
    }

    private Result<CleanupReport> Run(CleanupRequest request, ImmutableArray<CredentialEntry> current)
    {
        var checkedEntries = request.Selection
            .Select(selected => (Selected: selected, Error: Check(selected, request.Settings, current)))
            .ToImmutableArray();
        var deletable = checkedEntries.Where(item => item.Error is null).Select(item => item.Selected).ToImmutableArray();
        return Backup(request, deletable).Map(backupId => new CleanupReport(
            backupId.Value,
            [.. checkedEntries.Select(item => Finish(item.Selected, item.Error))]));
    }

    /// <summary>Geschützte Einträge werden abgelehnt, auch wenn die Oberfläche sie durchließe.</summary>
    private ErrorCode? Check(AssessedEntry selected, CleanerSettings settings, ImmutableArray<CredentialEntry> current)
    {
        if (ProtectionPolicy.IsProtected(selected.Entry, settings, knownTargets.Load()))
        {
            return ErrorCode.ProtectedEntry;
        }

        var now = current.FirstOrDefault(entry => entry.Id == selected.Entry.Id);
        return now is null
            ? ErrorCode.NotFound
            : now.LastWritten == selected.Entry.LastWritten ? null : ErrorCode.EntryChanged;
    }

    /// <summary>Scheitert die Sicherung, bleibt der Speicher unverändert.</summary>
    private Result<BackupReference> Backup(CleanupRequest request, ImmutableArray<AssessedEntry> entries) =>
        request.CreateBackup && !entries.IsEmpty
            ? backupWriter.Write([.. entries.Select(assessed => assessed.Entry.Id)], BackupReason.Cleanup)
                .Map(id => new BackupReference(id))
            : Result.Success(new BackupReference(null));

    private CleanupOutcome Finish(AssessedEntry selected, ErrorCode? rejected)
    {
        var id = selected.Entry.Id;
        var rules = selected.Findings.Select(finding => finding.Rule).Distinct().ToImmutableArray();
        if (rejected is { } reason)
        {
            log.Append(new AuditEntry(clock.GetUtcNow(), AuditAction.Skipped, id, rules, reason));
            return new CleanupOutcome(id, reason, IsSkipped: true);
        }

        return new CleanupOutcome(id, store.Delete(new Removal(id, rules)).FindError());
    }

    private sealed record BackupReference(Guid? Value);
}
