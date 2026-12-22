using CredentialCleaner.Domain;

namespace CredentialCleaner.Analysis;

/// <summary>Meldet Einträge bekannter Programme, die nicht mehr installiert sind.</summary>
public sealed class OrphanedRule : ICleanupRule
{
    public RuleId Id => RuleId.Orphaned;

    public IEnumerable<Finding> Evaluate(AnalysisContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        // Ohne Liste der Programme lässt sich nichts beurteilen.
        return context.InstalledPrograms.IsEmpty
            ? []
            : context.Entries
                .Where(entry => IsOrphaned(entry, context))
                .Select(entry => new Finding(entry.Id, Id, IsPreselected: true));
    }

    private static bool IsOrphaned(CredentialEntry entry, AnalysisContext context) =>
        context.KnownTargets.Programs.FirstOrDefault(program =>
            entry.Id.Target.StartsWith(program.TargetPrefix, StringComparison.OrdinalIgnoreCase)) is { } owner
        && !context.InstalledPrograms.Any(installed =>
            installed.Contains(owner.ProgramName, StringComparison.OrdinalIgnoreCase));
}
