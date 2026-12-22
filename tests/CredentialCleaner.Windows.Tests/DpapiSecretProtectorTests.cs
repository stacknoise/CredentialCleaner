using CredentialCleaner.Domain;

namespace CredentialCleaner.Windows.Tests;

/// <summary>DPAPI verschlüsselt nur im Speicher und berührt den Anmeldespeicher nicht.</summary>
public sealed class DpapiSecretProtectorTests
{
    private static readonly byte[] Plain = [1, 2, 3, 4];

    [Fact]
    public void Protected_bytes_can_be_read_again()
    {
        var protector = new DpapiSecretProtector();

        var encrypted = Value(protector.Protect(Plain));

        Assert.NotEqual(Plain, encrypted);
        Assert.Equal(Plain, Value(protector.Unprotect(encrypted)));
    }

    [Fact]
    public void Foreign_bytes_are_rejected() =>
        Assert.Equal(ErrorCode.ProtectionFailed, new DpapiSecretProtector().Unprotect(Plain).FindError());

    private static byte[] Value(Result<byte[]> result) =>
        result.Match(value => value, error => throw new InvalidOperationException(error.ToString()));
}
