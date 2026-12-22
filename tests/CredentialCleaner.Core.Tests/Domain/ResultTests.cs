using System.Globalization;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Domain;

public sealed class ResultTests
{
    private const int Value = 42;
    private const ErrorCode Error = ErrorCode.AccessDenied;

    [Fact]
    public void Success_carries_the_value()
    {
        var result = Result.Success(Value);

        Assert.True(result.IsSuccess);
        Assert.Equal(Describe(Value), Describe(result));
    }

    [Fact]
    public void Failure_carries_the_error()
    {
        var result = Result.Failure<int>(Error);

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.ToString(), Describe(result));
    }

    [Fact]
    public void Results_with_equal_content_are_equal() =>
        Assert.Equal(Result.Success(Value), Result.Success(Value));

    [Fact]
    public void Success_with_default_value_differs_from_failure() =>
        Assert.NotEqual(Result.Success(default(int)), Result.Failure<int>(Error));

    [Fact]
    public void Match_requires_both_handlers()
    {
        var result = Result.Success(Value);

        Assert.Throws<ArgumentNullException>(() => result.Match(null!, error => error.ToString()));
        Assert.Throws<ArgumentNullException>(() => result.Match(Describe, null!));
    }

    private static string Describe(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Describe(Result<int> result) =>
        result.Match(Describe, error => error.ToString());
}
