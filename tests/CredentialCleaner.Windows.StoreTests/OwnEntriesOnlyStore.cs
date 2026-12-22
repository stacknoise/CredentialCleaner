using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Windows.StoreTests;

/// <summary>
/// Doppelte Sicherung: Geschrieben und gelöscht wird nur auf den Testrechnern von GitHub und nur,
/// was die Tests selbst angelegt haben.
/// </summary>
internal sealed class OwnEntriesOnlyStore(ICredentialStore inner) : ICredentialStore
{
    public const string Prefix = "credentialcleaner-test-";

    private const string ActionsVariable = "GITHUB_ACTIONS";
    private const string ActionsValue = "true";
    private const string RunnerVariable = "RUNNER_ENVIRONMENT";
    private const string HostedRunner = "github-hosted";
    private const string WrongMachine = "Diese Tests laufen nur auf den Testrechnern von GitHub.";
    private const string ForeignEntry = "Der Eintrag stammt nicht von den Tests.";

    public bool CanHold(CredentialType type) => inner.CanHold(type);

    public Result<ImmutableArray<CredentialEntry>> ReadAll() => Guarded().ReadAll();

    public Result<StoredCredential> Export(CredentialId id) => Guarded(id).Export(id);

    public Result<CredentialId> Write(StoredCredential credential) =>
        Guarded(credential.Entry.Id).Write(credential);

    public Result<CredentialId> Delete(Removal removal) => Guarded(removal.Entry).Delete(removal);

    private ICredentialStore Guarded(CredentialId id) =>
        id.Target.StartsWith(Prefix, StringComparison.Ordinal)
            ? Guarded()
            : throw new InvalidOperationException(ForeignEntry);

    private ICredentialStore Guarded() =>
        Environment.GetEnvironmentVariable(ActionsVariable) == ActionsValue
        && Environment.GetEnvironmentVariable(RunnerVariable) == HostedRunner
            ? inner
            : throw new InvalidOperationException(WrongMachine);
}
