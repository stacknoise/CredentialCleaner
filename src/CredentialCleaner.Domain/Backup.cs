using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Ein gesicherter Eintrag. Geheimnisse stehen nur verschlüsselt in <paramref name="Payload"/>.</summary>
public sealed record BackupEntry(CredentialId Id, DateTimeOffset? LastWritten, byte[] Payload);

/// <summary>Eine Sicherung.</summary>
public sealed record Backup(Guid Id, DateTimeOffset Created, ImmutableArray<BackupEntry> Entries);
