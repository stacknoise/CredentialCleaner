using System.Collections.Immutable;

namespace CredentialCleaner.Application;

/// <summary>Nennt die installierten Programme.</summary>
public interface IInstalledPrograms
{
    public ImmutableArray<string> ReadNames();
}
