using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Application;

internal sealed class FailingCredentialStore : ICredentialStore
{
    public bool CanHold(CredentialType type) => true;

    public Result<ImmutableArray<CredentialEntry>> ReadAll() => Fail<ImmutableArray<CredentialEntry>>();

    public Result<StoredCredential> Export(CredentialId id) => Fail<StoredCredential>();

    public Result<CredentialId> Write(StoredCredential credential) => Fail<CredentialId>();

    public Result<CredentialId> Delete(Removal removal) => Fail<CredentialId>();

    private static Result<T> Fail<T>()
        where T : notnull => Result.Failure<T>(ErrorCode.AccessDenied);
}

internal sealed class RecordingHostResolver(params string[] unresolved) : IHostResolver
{
    public const string Address = "192.0.2.10";

    public List<string> Asked { get; } = [];

    public Task<ImmutableArray<string>> ResolveAsync(string host, CancellationToken cancellationToken)
    {
        Asked.Add(host);
        return Task.FromResult(unresolved.Contains(host) ? [] : ImmutableArray.Create(Address));
    }
}

internal sealed class FixedFacts : IInstalledPrograms, IKnownTargetsSource
{
    public ImmutableArray<string> ReadNames() => [CredentialEntryBuilder.UnrelatedProgram];

    public KnownTargets Load() => CredentialEntryBuilder.Known;
}

internal sealed class FixedClock : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => CredentialEntryBuilder.Now;
}
