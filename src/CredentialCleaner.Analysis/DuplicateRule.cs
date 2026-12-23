using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>
/// Gleicher Typ, Benutzer und Server. Vorausgewählt wird ein Eintrag nur, wenn es für denselben Dienst
/// einen neueren gibt. Gleicher Server mit anderem Präfix, Protokoll, Pfad, Benutzerteil oder anderer Abfrage ist nur ein Hinweis,
/// ebenso jedes Duplikat, bei dem ein Datum fehlt, etwa bei Webanmeldeinformationen.
/// </summary>
public sealed class DuplicateRule : ICleanupRule
{
    private const int KeptEntries = 1;

    public RuleId Id => RuleId.Duplicate;

    public IEnumerable<Finding> Evaluate(AnalysisContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return Group(context)
            .Where(group => group.Count() > KeptEntries)
            .SelectMany(group => group.Any(candidate => candidate.Entry.LastWritten is null)
                ? Hint(group.Select(candidate => candidate.Entry))
                : Suggest(group.Select(candidate => (candidate.Entry, candidate.Server.Service))));
    }

    private static IEnumerable<IEnumerable<(CredentialEntry Entry, ServerAddress Server)>> Group(AnalysisContext context)
    {
        var candidates = context.Entries
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Id.UserName))
            .Select(entry => (Entry: entry, Server: TargetParser.FindServer(entry.Id)))
            .Where(candidate => candidate.Server is not null)
            .Select(candidate => (candidate.Entry, Server: candidate.Server!))
            .ToList();
        var aliases = new ServerAliases(candidates.Select(candidate => candidate.Server.Host), context.Addresses);
        return candidates.GroupBy(candidate => (
            candidate.Entry.Id.Type,
            aliases.Resolve(candidate.Server.Host),
            candidate.Server.Port,
            User: candidate.Entry.Id.UserName.ToUpperInvariant()));
    }

    private IEnumerable<Finding> Hint(IEnumerable<CredentialEntry> group) =>
        group.Select(entry => new Finding(
            entry.Id,
            Id,
            IsPreselected: false,
            group.Where(other => other.Id != entry.Id).Select(other => other.Id).FirstOrDefault()));

    private IEnumerable<Finding> Suggest(IEnumerable<(CredentialEntry Entry, string Service)> group)
    {
        var newestFirst = group
            .OrderByDescending(candidate => candidate.Entry.LastWritten)
            .ThenBy(candidate => candidate.Entry.Id.Target, StringComparer.Ordinal)
            .ToList();
        return newestFirst.Skip(KeptEntries).Select(older => Compare(
            older.Entry,
            newestFirst.First(candidate => candidate.Service == older.Service).Entry,
            newestFirst.First().Entry));
    }

    private Finding Compare(CredentialEntry entry, CredentialEntry newestOfService, CredentialEntry newest) =>
        entry.Id == newestOfService.Id
            ? new Finding(entry.Id, Id, IsPreselected: false, newest.Id)
            : new Finding(entry.Id, Id, IsPreselected: true, newestOfService.Id);
}
