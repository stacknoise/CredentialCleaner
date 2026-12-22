using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Ein Zielpräfix, das zu einem bekannten Programm gehört.</summary>
public sealed record KnownProgram(string TargetPrefix, string ProgramName);

/// <summary>Bekannte Ziele: Systemeinträge und Programme.</summary>
public sealed record KnownTargets(
    ImmutableArray<string> ProtectedPrefixes,
    ImmutableArray<KnownProgram> Programs);
