using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Ein Löschauftrag samt den Regeln, die ihn begründen.</summary>
public sealed record Removal(CredentialId Entry, ImmutableArray<RuleId> Rules);
