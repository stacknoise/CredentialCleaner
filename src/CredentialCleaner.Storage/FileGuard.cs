using System.Text.Json;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Einzige Stelle, die Dateifehler in Ergebnisse übersetzt.</summary>
internal static class FileGuard
{
    public static Result<T> Run<T>(Func<T> action)
        where T : notnull
    {
        try
        {
            return Result.Success(action());
        }
        catch (Exception exception) when (IsExpected(exception))
        {
            return Result.Failure<T>(
                exception is UnauthorizedAccessException ? ErrorCode.AccessDenied : ErrorCode.StorageFailed);
        }
    }

    private static bool IsExpected(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or JsonException;
}
