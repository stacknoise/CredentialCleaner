using System.Collections.Immutable;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Schreibt das Protokoll in eine Datei nach Wahl des Benutzers.</summary>
public interface IAuditExporter
{
    public Result<string> Export(ImmutableArray<AuditEntry> entries, string path);
}
