using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.Application.Scenario;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Application;

public sealed class StoreDecoratorTests
{
    private const string Target = "files.example.test";

    private readonly CredentialEntry _entry = Entry(Target);

    [Fact]
    public void Composite_reads_all_stores_and_routes_by_type()
    {
        var store = new CompositeCredentialStore([new InMemoryCredentialStore(_entry)]);
        var removal = new Removal(_entry.Id, []);

        var exported = Value(store.Export(_entry.Id));
        Value(store.Delete(removal));
        Value(store.Write(exported));

        Assert.True(store.CanHold(CredentialType.Web));
        Assert.Equal(_entry.Id, Assert.Single(Value(store.ReadAll())).Id);
    }

    [Fact]
    public void Composite_without_a_matching_store_reports_it()
    {
        var store = new CompositeCredentialStore([]);
        var stored = new StoredCredential(_entry, new CredentialSecrets());

        Assert.False(store.CanHold(CredentialType.Web));
        Assert.Equal(ErrorCode.StoreUnavailable, store.Export(_entry.Id).FindError());
        Assert.Equal(ErrorCode.StoreUnavailable, store.Write(stored).FindError());
        Assert.Equal(ErrorCode.StoreUnavailable, store.Delete(new Removal(_entry.Id, [])).FindError());
    }

    [Fact]
    public void Composite_passes_on_the_first_read_error()
    {
        var store = new CompositeCredentialStore([new InMemoryCredentialStore(), new FailingCredentialStore()]);

        Assert.Equal(ErrorCode.AccessDenied, store.ReadAll().FindError());
    }

    [Theory]
    [InlineData(CredentialType.Generic, OtherUser, true)]
    [InlineData(CredentialType.Web, OtherUser, false)]
    [InlineData(CredentialType.Web, User, true)]
    public void Only_web_entries_are_kept_apart_by_user(CredentialType type, string userName, bool same)
    {
        var first = Entry(Target, type).Id;
        var second = Entry(Target.ToUpperInvariant(), type, userName).Id;

        Assert.Equal(same, CredentialIdentity.SameSlot(first, second));
    }

    [Fact]
    public void Date_store_passes_entries_without_date_through()
    {
        var dates = new InMemoryDates();
        var store = new DatePreservingCredentialStore(new InMemoryCredentialStore(), dates);

        Value(store.Write(new StoredCredential(_entry, new CredentialSecrets())));

        Assert.Empty(Value(dates.Read()));
        Assert.True(store.CanHold(_entry.Id.Type));
    }

    [Fact]
    public void Results_combine_to_the_first_error()
    {
        Result<string>[] results = [Result.Success(Target), Result.Failure<string>(ErrorCode.NotFound)];

        Assert.Equal(ErrorCode.NotFound, results.Combine().FindError());
        Assert.Equal(Target, Assert.Single(Value(results.TakeWhile(result => result.IsSuccess).Combine())));
    }
}
