using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Storage.Writing;

internal enum WriteStatus
{
    /// <summary>Both variables are written.</summary>
    Written,

    /// <summary>A variable belongs to someone else and there was no answer. Nothing was written.</summary>
    Conflict,

    /// <summary>The write failed. <see cref="WriteResult.Message"/> says why.</summary>
    Failed,
}

/// <summary>The outcome of writing a config.</summary>
internal sealed class WriteResult
{
    private WriteResult(
        WriteStatus status,
        string? message,
        IEnumerable<ConfigConflict> conflicts,
        IEnumerable<ConfigWarning> warnings,
        (string VariableName, string BackupName)? backup = null,
        LocalizableText? reason = null
    )
    {
        Status = status;
        Message = message;
        Reason = reason;
        Conflicts = ReadOnlyLists.Copy(conflicts);
        Warnings = ReadOnlyLists.Copy(warnings);
        Backup = backup;
    }

    public WriteStatus Status { get; }

    /// <summary>The reason for <see cref="WriteStatus.Conflict"/> and <see cref="WriteStatus.Failed"/>, in English.</summary>
    public string? Message { get; }

    /// <summary>Why nothing was written, as the window shows it. <c>null</c> if the write worked.</summary>
    public LocalizableText? Reason { get; }

    /// <summary>The variables that belong to someone else. Empty unless the status is <see cref="WriteStatus.Conflict"/>.</summary>
    public IReadOnlyList<ConfigConflict> Conflicts { get; }

    /// <summary>Warnings such as <see cref="ConfigWarningCode.BackupCreated"/>, already written to the log.</summary>
    public IReadOnlyList<ConfigWarning> Warnings { get; }

    /// <summary>
    /// The variable that was backed up and the name of its backup, or <c>null</c> if the write made no backup. Set only
    /// for <see cref="WriteStatus.Written"/>.
    /// </summary>
    public (string VariableName, string BackupName)? Backup { get; }

    public static WriteResult Written(
        IEnumerable<ConfigWarning> warnings,
        (string VariableName, string BackupName)? backup
    ) => new(WriteStatus.Written, null, new List<ConfigConflict>(), warnings, backup);

    public static WriteResult Conflicted(IEnumerable<ConfigConflict> conflicts) =>
        new(
            WriteStatus.Conflict,
            StorageMessages.Conflict,
            conflicts,
            new List<ConfigWarning>(),
            reason: LocalizableText.Verbatim(StorageMessages.Conflict)
        );

    public static WriteResult Failure(string message, IEnumerable<ConfigWarning> warnings, LocalizableText reason) =>
        new(WriteStatus.Failed, message, new List<ConfigConflict>(), warnings, reason: reason);
}
