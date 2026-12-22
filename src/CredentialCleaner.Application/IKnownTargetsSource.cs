using CredentialCleaner.Domain;

namespace CredentialCleaner.Application;

/// <summary>Liefert die bekannten Ziele.</summary>
public interface IKnownTargetsSource
{
    public KnownTargets Load();
}
