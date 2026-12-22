using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Application;

internal sealed class InMemoryCredentialStore(params CredentialEntry[] entries) : ICredentialStore
{
    public Result<ImmutableArray<CredentialEntry>> ReadAll() => Result.Success(ImmutableArray.Create(entries));
}

internal sealed class FailingCredentialStore : ICredentialStore
{
    public Result<ImmutableArray<CredentialEntry>> ReadAll() =>
        Result.Failure<ImmutableArray<CredentialEntry>>(ErrorCode.AccessDenied);
}

internal sealed class RecordingHostResolver(params string[] unresolved) : IHostResolver
{
    public List<string> Asked { get; } = [];

    public Task<bool> CanResolveAsync(string host, CancellationToken cancellationToken)
    {
        Asked.Add(host);
        return Task.FromResult(!unresolved.Contains(host));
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
