using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>
/// Gleicher Typ, Benutzer und Server. Der neueste Eintrag bleibt, die älteren werden vorausgewählt.
/// Webanmeldeinformationen haben kein Datum, dort sind alle nur ein Hinweis.
/// </summary>
public sealed class DuplicateRule : ICleanupRule
{
    private const int KeptEntries = 1;

    public RuleId Id => RuleId.Duplicate;

    public IEnumerable<Finding> Evaluate(AnalysisContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Entries
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Id.UserName))
            .Select(entry => (Entry: entry, Server: TargetParser.FindServer(entry.Id)))
            .Where(candidate => candidate.Server is not null)
            .GroupBy(
                candidate => (candidate.Entry.Id.Type, candidate.Server, User: candidate.Entry.Id.UserName.ToUpperInvariant()),
                candidate => candidate.Entry)
            .Where(group => group.Count() > KeptEntries)
            .SelectMany(group => group.Key.Type is CredentialType.Web ? Hint(group) : Suggest(group));
    }

    private IEnumerable<Finding> Hint(IEnumerable<CredentialEntry> group) =>
        group.Select(entry => new Finding(
            entry.Id, Id, IsPreselected: false, group.First(other => other.Id != entry.Id).Id));

    private IEnumerable<Finding> Suggest(IEnumerable<CredentialEntry> group)
    {
        var newestFirst = group
            .OrderByDescending(entry => entry.LastWritten)
            .ThenBy(entry => entry.Id.Target, StringComparer.Ordinal)
            .ToList();
        var kept = newestFirst.First().Id;
        return newestFirst.Skip(KeptEntries).Select(entry => new Finding(entry.Id, Id, IsPreselected: true, kept));
    }
}
