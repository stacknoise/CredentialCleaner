using System.Reflection;

namespace CredentialCleaner.Tests.Shared;

/// <summary>Findet Dateien des Repositorys, egal wo die Tests laufen.</summary>
internal static class RepositoryPath
{
    private const string RootKey = "RepositoryRoot";

    public static string Of(string relativePath) => Path.Combine(TestMetadata.Read(RootKey), relativePath);
}

/// <summary>Liest Werte, die der Build in die Testassembly schreibt.</summary>
internal static class TestMetadata
{
    public static string Read(string key) =>
        typeof(TestMetadata).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(metadata => metadata.Key == key).Value!;
}
