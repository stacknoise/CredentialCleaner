using System.Collections.Immutable;
using System.Runtime.InteropServices;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using Windows.Security.Credentials;

namespace CredentialCleaner.Windows;

/// <summary>Liest Webanmeldeinformationen. Das Kennwort wird dabei nicht abgerufen.</summary>
public sealed class WebVaultStore : ICredentialStore
{
    public Result<ImmutableArray<CredentialEntry>> ReadAll()
    {
        try
        {
            return Result.Success(Read(new PasswordVault().RetrieveAll()));
        }
        catch (UnauthorizedAccessException)
        {
            return Result.Failure<ImmutableArray<CredentialEntry>>(ErrorCode.AccessDenied);
        }
        catch (COMException)
        {
            return Result.Failure<ImmutableArray<CredentialEntry>>(ErrorCode.StoreUnavailable);
        }
    }

    private static ImmutableArray<CredentialEntry> Read(IEnumerable<PasswordCredential> credentials) =>
    [
        .. credentials.SelectMany(credential => Map(credential.Resource, credential.UserName)),
    ];

    private static ImmutableArray<CredentialEntry> Map(string resource, string userName) =>
        CredentialEntry
            .Create(new CredentialId(CredentialType.Web, resource, userName), lastWritten: null)
            .Match(entry => ImmutableArray.Create(entry), _ => []);
}
