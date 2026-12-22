using System.Runtime.InteropServices;
using CredentialCleaner.Domain;
using Windows.Win32.Foundation;

namespace CredentialCleaner.Windows;

/// <summary>Einzige Stelle, die Win32-Fehlercodes deutet.</summary>
internal static class NativeCall
{
    public static WIN32_ERROR LastError() => (WIN32_ERROR)Marshal.GetLastPInvokeError();

    public static ErrorCode ToErrorCode(WIN32_ERROR error) =>
        error switch
        {
            WIN32_ERROR.ERROR_NOT_FOUND => ErrorCode.NotFound,
            WIN32_ERROR.ERROR_ACCESS_DENIED => ErrorCode.AccessDenied,
            _ => ErrorCode.StoreUnavailable,
        };

    /// <summary>Ergebnis eines Aufrufs, der Erfolg als Wahrheitswert meldet. Direkt nach dem Aufruf nutzen.</summary>
    public static Result<T> Check<T>(bool succeeded, T value)
        where T : notnull =>
        succeeded ? Result.Success(value) : Result.Failure<T>(ToErrorCode(LastError()));
}
