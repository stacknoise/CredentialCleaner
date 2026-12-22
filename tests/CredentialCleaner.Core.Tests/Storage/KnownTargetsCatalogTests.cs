using CredentialCleaner.Storage;

namespace CredentialCleaner.Core.Tests.Storage;

public sealed class KnownTargetsCatalogTests
{
    [Fact]
    public void Shipped_file_is_complete()
    {
        var known = new KnownTargetsCatalog().Load();

        Assert.NotEmpty(known.ProtectedPrefixes);
        Assert.All(known.ProtectedPrefixes, prefix => Assert.False(string.IsNullOrWhiteSpace(prefix)));
        Assert.All(known.Programs, program =>
        {
            Assert.False(string.IsNullOrWhiteSpace(program.TargetPrefix));
            Assert.False(string.IsNullOrWhiteSpace(program.ProgramName));
        });
    }
}
