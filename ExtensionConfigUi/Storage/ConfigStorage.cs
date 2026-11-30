using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage.Host;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Storage.Reading;

namespace ExtensionConfigUi.Storage;

/// <summary>
/// Reads and writes a config in the global variables. It never throws what the host throws: a failure of the host is a
/// <c>Failed</c> result. The warnings and failures of a result are written to the log once, by <c>Read</c> and by the
/// <see cref="WriteOperation"/> of <c>Write</c>.
/// </summary>
internal sealed class ConfigStorage
{
    private readonly IVariableStore _store;

    public ConfigStorage(IVariableStore store)
    {
        _store = Guard.NotNull(store, nameof(store));
    }

    /// <summary>
    /// Reads the two variables and reports who owns them, which values are stored and what is worth a warning. It writes
    /// nothing.
    /// </summary>
    public ReadResult Read(ConfigDescription description)
    {
        Guard.NotNull(description, nameof(description));
        if (
            !HostCall.TryRun(
                () => OwnershipCheck.Inspect(_store, description),
                out OwnershipReport? report,
                out string error
            )
        )
        {
            string message = StorageMessages.ReadingFailed(error);
            WarningLog.Write(_store, message);
            return ReadResult.Failure(message);
        }

        if (report.FormatTooNew)
        {
            return ReadResult.TooOld(report, StorageMessages.LibraryTooOld);
        }

        List<ConfigWarning> warnings = ReadWarnings.Collect(report, description);
        WarningLog.WriteAll(_store, warnings);
        return ReadResult.Ready(report, warnings);
    }
}
