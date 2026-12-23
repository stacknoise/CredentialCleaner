namespace CredentialCleaner.App.Tests;

/// <summary>Ein eigener Ordner je Test, danach wieder weg.</summary>
internal sealed class TemporaryFolder : IDisposable
{
    public string Path { get; } = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(Path, recursive: true);
}
