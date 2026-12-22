namespace CredentialCleaner.Domain;

/// <summary>Enthält entweder einen Wert oder einen <see cref="ErrorCode"/>, nie beides.</summary>
public sealed record Result<T>
    where T : notnull
{
    private readonly T? _value;
    private readonly ErrorCode? _error;

    internal Result(T? value, ErrorCode? error)
    {
        _value = value;
        _error = error;
    }

    public bool IsSuccess => _error is null;

    /// <summary>Zwingt den Aufrufer, Erfolg und Fehler zu behandeln.</summary>
    public TOutput Match<TOutput>(Func<T, TOutput> onSuccess, Func<ErrorCode, TOutput> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);
        return _error is { } error ? onFailure(error) : onSuccess(_value!);
    }
}
