using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;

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
}

/// <summary>The outcome of writing a config.</summary>
internal sealed class WriteResult
{
    private WriteResult(
        WriteStatus status,
        string? message,
        IEnumerable<ConflictInfo> conflicts,
        IEnumerable<ConfigWarning> warnings
    )
    {
        Status = status;
        Message = message;
        Conflicts = ReadOnlyLists.Copy(conflicts);
        Warnings = ReadOnlyLists.Copy(warnings);
    }

    public WriteStatus Status { get; }

    /// <summary>The reason for <see cref="WriteStatus.Conflict"/> and <see cref="WriteStatus.Failed"/>, in English.</summary>
    public string? Message { get; }

    /// <summary>The variables that belong to someone else. Empty unless the status is <see cref="WriteStatus.Conflict"/>.</summary>
    public IReadOnlyList<ConflictInfo> Conflicts { get; }

    /// <summary>Warnings such as <see cref="ConfigWarningCode.BackupCreated"/>, already written to the log.</summary>
    public IReadOnlyList<ConfigWarning> Warnings { get; }

    public static WriteResult Written(IEnumerable<ConfigWarning> warnings) =>
        new(WriteStatus.Written, null, new List<ConflictInfo>(), warnings);

    public static WriteResult Conflicted(IEnumerable<ConflictInfo> conflicts) =>
        new(WriteStatus.Conflict, StorageMessages.Conflict, conflicts, new List<ConfigWarning>());

    public static WriteResult Failure(string message, IEnumerable<ConfigWarning> warnings) =>
        new(WriteStatus.Failed, message, new List<ConflictInfo>(), warnings);
}
