using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Storage.Writing;

namespace ExtensionConfigUi.Storage.Host;

/// <summary>
/// Writes warnings and failures to the log of the host. <see cref="ConfigStorage"/> and <see cref="WriteOperation"/> do
/// it once for each result, so callers above them must not write the same text again.
/// </summary>
internal static class WarningLog
{
    private const string _prefix = "[ExtensionConfigUi] ";

    public static void WriteAll(IVariableStore store, IEnumerable<ConfigWarning> warnings)
    {
        foreach (ConfigWarning warning in warnings)
        {
            Write(store, warning.ToString());
        }
    }

    public static void Write(IVariableStore store, string message)
    {
        // A failing log leaves nothing to report to.
        HostCall.TryRun(() => store.LogWarn(_prefix + message), out _);
    }
}
