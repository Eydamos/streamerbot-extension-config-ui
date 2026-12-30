using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage.Host;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.Storage.Writing;

/// <summary>
/// One attempt to write a config: backup of foreign content, then the schema, then the values. It reads both variables
/// again and applies the answer of the user to what it finds now. It never overwrites a variable of someone else
/// without an answer.
/// </summary>
internal sealed class WriteOperation
{
    private readonly IVariableStore _store;
    private readonly ConfigDescription _description;
    private readonly ConfigValues _values;
    private readonly ConflictResolution _resolution;
    private readonly List<ConfigWarning> _warnings = new();
    private (string VariableName, string BackupName)? _backup;

    public WriteOperation(
        IVariableStore store,
        ConfigDescription description,
        ConfigValues values,
        ConflictResolution resolution
    )
    {
        _store = store;
        _description = description;
        _values = values;
        _resolution = resolution;
    }

    public WriteResult Run() =>
        HostCall.TryRun(Execute, out WriteResult? result, out string error)
            ? result
            : Fail(StorageMessages.WritingFailed(error), LocalizableText.Verbatim(error));

    private WriteResult Execute()
    {
        OwnershipReport report = OwnershipCheck.Inspect(_store, _description);
        if (report.FormatTooNew)
        {
            var tooOld = new LocalizableText(FailureKeys.LibraryTooOld);
            return Fail(tooOld.In(UiLocalizer.English), tooOld);
        }

        if (report.HasConflict && _resolution == ConflictResolution.None)
        {
            return WriteResult.Conflicted(report.ToConflicts());
        }

        // Both texts exist before the first write, so a serialization error changes nothing.
        string schemaText = SchemaWriter.Write(_description);
        string valuesText = ValuesWriter.Write(_values);
        return Write(report, schemaText, valuesText);
    }

    private WriteResult Write(OwnershipReport report, string schemaText, string valuesText)
    {
        if (NeedsBackup(report))
        {
            BackUp(report.Values);
        }

        // A failure of the backup or the schema ends in Run, nothing needs a rollback yet. Only the values do.
        _store.Set(report.Schema.VariableName, schemaText);
        if (!HostCall.TryRun(() => _store.Set(report.Values.VariableName, valuesText), out string error))
        {
            RestoreSchema(report.Schema);
            return Fail(StorageMessages.WritingValuesFailed(error), LocalizableText.Verbatim(error));
        }

        WarningLog.WriteAll(_store, _warnings);
        return WriteResult.Written(_warnings, _backup);
    }

    /// <summary>
    /// The old content of the values variable is backed up if it is not recognizable (always), or if it is foreign and the
    /// user chose to replace it. Our own content and missing content need no backup.
    /// </summary>
    private bool NeedsBackup(OwnershipReport report) =>
        report.ValuesUnreadable
        || (report.Values.State == OwnerState.Foreign && _resolution == ConflictResolution.ReplaceStoredValues);

    private void BackUp(VariableOwner values)
    {
        string backupName = VariableNames.Backup(_description.Name);
        _store.Set(backupName, values.Text!);
        _backup = (values.VariableName, backupName);
        _warnings.Add(
            new ConfigWarning(
                ConfigWarningCode.BackupCreated,
                "The old content of '" + values.VariableName + "' was saved to '" + backupName + "'.",
                null,
                values.VariableName,
                backupName
            )
        );
    }

    private void RestoreSchema(VariableOwner schema)
    {
        Action restore = schema.Text is null
            ? () => _store.Unset(schema.VariableName)
            : () => _store.Set(schema.VariableName, schema.Text);
        if (!HostCall.TryRun(restore, out string error))
        {
            _warnings.Add(
                new ConfigWarning(
                    ConfigWarningCode.RollbackFailed,
                    "The schema '" + schema.VariableName + "' could not be restored: " + error,
                    null,
                    schema.VariableName,
                    error
                )
            );
        }
    }

    private WriteResult Fail(string message, LocalizableText reason)
    {
        WarningLog.Write(_store, message);
        WarningLog.WriteAll(_store, _warnings);
        return WriteResult.Failure(message, _warnings, reason);
    }
}
