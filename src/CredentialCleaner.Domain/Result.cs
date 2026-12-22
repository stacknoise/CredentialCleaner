namespace CredentialCleaner.Domain;

/// <summary>Erzeugt Ergebnisse für Vorgänge, die erwartbar scheitern können.</summary>
public static class Result
{
    public static Result<T> Success<T>(T value)
        where T : notnull => new(value, error: null);

    public static Result<T> Failure<T>(ErrorCode error)
        where T : notnull => new(value: default, error);
}
