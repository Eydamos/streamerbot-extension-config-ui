using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage.Host;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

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
            LocalizableText reason = StorageMessages.ReadingFailed(error);
            WarningLog.Write(_store, reason.In(UiLocalizer.English));
            return ReadResult.Failure(reason);
        }

        if (report.FormatTooNew)
        {
            return ReadResult.TooOld(report);
        }

        List<ConfigWarning> warnings = ReadWarnings.Collect(report, description);
        WarningLog.WriteAll(_store, warnings);
        return ReadResult.Ready(report, warnings);
    }

    /// <summary>
    /// Writes the config: backup of foreign content, then the schema, then the values. It reads both variables again
    /// and applies the answer of the user to what it finds now. It never overwrites a variable of someone else without an
    /// answer.
    /// </summary>
    /// <exception cref="ArgumentException">The values belong to another description. This is a programming error.</exception>
    public WriteResult Write(ConfigDescription description, ConfigValues values, ConflictResolution resolution)
    {
        Guard.NotNull(description, nameof(description));
        Guard.NotNull(values, nameof(values));
        if (!ReferenceEquals(values.Description, description))
        {
            throw new ArgumentException("The values belong to another description.", nameof(values));
        }

        return new WriteOperation(_store, description, values, resolution).Run();
    }
}
