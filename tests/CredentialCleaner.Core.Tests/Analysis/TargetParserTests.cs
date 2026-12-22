using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Analysis;

public sealed class TargetParserTests
{
    [Theory]
    [InlineData(CredentialType.Generic, "git:https://Files.Example.Test", "files.example.test", null)]
    [InlineData(CredentialType.Generic, "https://user@files.example.test:8443/path", "files.example.test", 8443)]
    [InlineData(CredentialType.Generic, "https://files.example.test:443", "files.example.test", null)]
    [InlineData(CredentialType.Generic, "TERMSRV/srv01.example.test.", "srv01.example.test", null)]
    [InlineData(CredentialType.DomainPassword, "termsrv/SRV01:3390", "srv01", 3390)]
    [InlineData(CredentialType.DomainPassword, "SRV01", "srv01", null)]
    [InlineData(CredentialType.Web, "https://files.example.test/", "files.example.test", null)]
    public void Server_is_read_from_the_target(CredentialType type, string target, string host, int? port)
    {
        var server = Find(type, target);

        Assert.Equal((host, port), (server?.Host, server?.Port));
    }

    [Theory]
    [InlineData(CredentialType.Generic, "git:https://files.example.test", "git:/https///")]
    [InlineData(CredentialType.Generic, "TERMSRV/files.example.test", "termsrv")]
    [InlineData(CredentialType.DomainPassword, "files", "")]
    public void Service_tells_apart_what_the_entry_is_for(CredentialType type, string target, string service) =>
        Assert.Equal(service, Find(type, target)?.Service);

    [Theory]
    [InlineData(CredentialType.Generic, "SRV01")]
    [InlineData(CredentialType.Generic, "gh:files.example.test:")]
    [InlineData(CredentialType.Generic, "file:///tmp/sample")]
    [InlineData(CredentialType.DomainPassword, "*.example.test")]
    [InlineData(CredentialType.DomainExtended, "Domain:target=sample")]
    [InlineData(CredentialType.Generic, "https://xn--\u00fc.test")]
    public void Target_without_server_yields_nothing(CredentialType type, string target) =>
        Assert.Null(Find(type, target));

    private static ServerAddress? Find(CredentialType type, string target) =>
        TargetParser.FindServer(new CredentialId(type, target, CredentialEntryBuilder.User));
}
