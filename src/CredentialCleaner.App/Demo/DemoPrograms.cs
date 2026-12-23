using System.Collections.Immutable;
using CredentialCleaner.Application;

namespace CredentialCleaner.App.Demo;

/// <summary>Adobe fehlt, damit dessen Eintrag als verwaist gilt.</summary>
internal sealed class DemoPrograms : IInstalledPrograms
{
    private static readonly ImmutableArray<string> Names = ["Microsoft OneDrive", "Git"];

    public ImmutableArray<string> ReadNames() => Names;
}
