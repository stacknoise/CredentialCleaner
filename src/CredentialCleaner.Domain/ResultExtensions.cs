using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Verkettet Ergebnisse, damit Fehler ohne Verzweigungen weitergereicht werden.</summary>
public static class ResultExtensions
{
    public static Result<TOutput> Then<T, TOutput>(this Result<T> result, Func<T, Result<TOutput>> next)
        where T : notnull
        where TOutput : notnull
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(next);
        return result.Match(next, Result.Failure<TOutput>);
    }

    public static Result<TOutput> Map<T, TOutput>(this Result<T> result, Func<T, TOutput> map)
        where T : notnull
        where TOutput : notnull
    {
        ArgumentNullException.ThrowIfNull(map);
        return result.Then(value => Result.Success(map(value)));
    }

    public static ErrorCode? FindError<T>(this Result<T> result)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.Match<ErrorCode?>(_ => null, error => error);
    }

    /// <summary>Alle Werte oder der erste Fehler.</summary>
    public static Result<ImmutableArray<T>> Combine<T>(this IEnumerable<Result<T>> results)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(results);
        return results.Aggregate(
            Result.Success(ImmutableArray<T>.Empty),
            (all, next) => all.Then(values => next.Map(values.Add)));
    }
}
