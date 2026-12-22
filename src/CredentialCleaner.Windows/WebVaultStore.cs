using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Text;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using Windows.Security.Credentials;

namespace CredentialCleaner.Windows;

/// <summary>Webanmeldeinformationen. Das Kennwort wird nur für die Sicherung abgerufen.</summary>
public sealed class WebVaultStore : ICredentialStore
{
    /// <summary>„Element nicht gefunden“ als HRESULT.</summary>
    private const int ElementNotFound = unchecked((int)0x80070490);

    public bool CanHold(CredentialType type) => type is CredentialType.Web;

    public Result<ImmutableArray<CredentialEntry>> ReadAll() => Guard(() => Read(new PasswordVault().RetrieveAll()));

    public Result<StoredCredential> Export(CredentialId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return CredentialEntry.Create(id, lastWritten: null).Then(entry => Guard(() =>
        {
            var found = new PasswordVault().Retrieve(id.Target, id.UserName);
            found.RetrievePassword();
            var secrets = new CredentialSecrets { Password = Encoding.Unicode.GetBytes(found.Password) };
            return new StoredCredential(entry, secrets);
        }));
    }

    public Result<CredentialId> Write(StoredCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        var id = credential.Entry.Id;
        var password = Encoding.Unicode.GetString(credential.Secrets.Password);
        return password.Length == default
            ? Result.Failure<CredentialId>(ErrorCode.InvalidEntry)
            : Guard(() =>
            {
                new PasswordVault().Add(new PasswordCredential(id.Target, id.UserName, password));
                return id;
            });
    }

    public Result<CredentialId> Delete(Removal removal)
    {
        ArgumentNullException.ThrowIfNull(removal);
        var id = removal.Entry;
        return Guard(() =>
        {
            var vault = new PasswordVault();
            vault.Remove(vault.Retrieve(id.Target, id.UserName));
            return id;
        });
    }

    private static Result<T> Guard<T>(Func<T> action)
        where T : notnull
    {
        try
        {
            return Result.Success(action());
        }
        catch (UnauthorizedAccessException)
        {
            return Result.Failure<T>(ErrorCode.AccessDenied);
        }
        catch (Exception exception) when (exception.HResult == ElementNotFound)
        {
            return Result.Failure<T>(ErrorCode.NotFound);
        }
        catch (COMException)
        {
            return Result.Failure<T>(ErrorCode.StoreUnavailable);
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
