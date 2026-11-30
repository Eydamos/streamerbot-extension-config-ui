using System;
using System.Diagnostics.CodeAnalysis;

namespace ExtensionConfigUi.Storage.Host;

/// <summary>
/// Runs a call into the host (global variables, log) and turns an exception into a message. The host must never get an
/// exception from the library, so this is the only place that catches the general exception type.
/// </summary>
internal static class HostCall
{
    /// <summary>Runs <paramref name="action"/>. On failure <paramref name="error"/> is the message of the exception.</summary>
    [SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "The host must never get an exception from the library, a failure is a result."
    )]
    public static bool TryRun(Action action, out string error)
    {
        try
        {
            action();
            error = string.Empty;
            return true;
        }
        catch (Exception exception)
        {
            error = exception.Message;
            return false;
        }
    }

    /// <summary>Runs <paramref name="function"/>. On failure <paramref name="error"/> is the message of the exception.</summary>
    public static bool TryRun<T>(Func<T> function, [NotNullWhen(true)] out T? result, out string error)
        where T : class
    {
        T? value = null;
        bool succeeded = TryRun(() => value = function(), out error);
        result = value;
        return succeeded;
    }
}
