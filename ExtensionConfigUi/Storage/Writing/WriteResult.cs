using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Storage.Ownership;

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

/// <summary>A variable that belongs to someone else.</summary>
internal sealed class ConflictInfo
{
    public ConflictInfo(string variableName, string? storedAuthor, string newAuthor)
    {
        VariableName = variableName;
        StoredAuthor = storedAuthor;
        NewAuthor = newAuthor;
    }

    public string VariableName { get; }

    /// <summary>The <c>$author</c> in the variable, or <c>null</c> if the owner is unknown.</summary>
    public string? StoredAuthor { get; }

    /// <summary>The <c>$author</c> of the extension that wants to write.</summary>
    public string NewAuthor { get; }

    /// <summary>The variables of the report that belong to someone else, in the order values, schema.</summary>
    public static IReadOnlyList<ConflictInfo> ListOf(OwnershipReport report) =>
        report.Conflicting.Select(owner => new ConflictInfo(owner.VariableName, owner.Author, report.OwnerId)).ToList();
}

/// <summary>The outcome of writing a config.</summary>
internal sealed class WriteResult
{
    private WriteResult(
        WriteStatus status,
        string? message,
        IEnumerable<ConflictInfo> conflicts,
        IEnumerable<ConfigWarning> warnings,
        (string VariableName, string BackupName)? backup = null,
        string? hostError = null
    )
    {
        Status = status;
        Message = message;
        HostError = hostError;
        Conflicts = ReadOnlyLists.Copy(conflicts);
        Warnings = ReadOnlyLists.Copy(warnings);
        Backup = backup;
    }

    public WriteStatus Status { get; }

    /// <summary>The reason for <see cref="WriteStatus.Conflict"/> and <see cref="WriteStatus.Failed"/>, in English.</summary>
    public string? Message { get; }

    /// <summary>The variables that belong to someone else. Empty unless the status is <see cref="WriteStatus.Conflict"/>.</summary>
    /// <summary>
    /// The text of the error that Streamer.bot or .NET gave, without the words of the library. It is in the language of the host, so
    /// it cannot be translated. <c>null</c> if the library found the problem itself.
    /// </summary>
    public string? HostError { get; }

    public IReadOnlyList<ConflictInfo> Conflicts { get; }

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
    ) => new(WriteStatus.Written, null, new List<ConflictInfo>(), warnings, backup);

    public static WriteResult Conflicted(IEnumerable<ConflictInfo> conflicts) =>
        new(WriteStatus.Conflict, StorageMessages.Conflict, conflicts, new List<ConfigWarning>());

    public static WriteResult Failure(string message, IEnumerable<ConfigWarning> warnings, string? hostError = null) =>
        new(WriteStatus.Failed, message, new List<ConflictInfo>(), warnings, hostError: hostError);
}
