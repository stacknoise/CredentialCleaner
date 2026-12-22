using System.Text.Json;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Liest die bekannten Ziele aus der eingebetteten Datei known-targets.json.</summary>
public sealed class KnownTargetsCatalog : IKnownTargetsSource
{
    private const string ResourceName = "known-targets.json";

    public KnownTargets Load()
    {
        using var stream = typeof(KnownTargetsCatalog).Assembly.GetManifestResourceStream(ResourceName)!;
        return JsonSerializer.Deserialize<KnownTargets>(stream, JsonSerializerOptions.Web)!;
    }
}
