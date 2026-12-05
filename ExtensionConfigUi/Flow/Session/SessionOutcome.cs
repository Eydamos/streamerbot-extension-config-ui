using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Writing;

namespace ExtensionConfigUi.Flow.Session;

/// <summary>
/// The end of a session: the status, the message in English and the warnings. The public result of <c>Show</c> is made from
/// it. It does not change.
/// </summary>
internal sealed class SessionOutcome
{
    private SessionOutcome(
        SessionStatus status,
        string? message,
        IEnumerable<ConfigWarning> warnings,
        IEnumerable<ConflictInfo>? conflicts = null,
        string? installedVersion = null,
        string? requiredVersion = null
    )
    {
        Status = status;
        Message = message;
        Warnings = ReadOnlyLists.Copy(warnings);
        Conflicts = ReadOnlyLists.Copy(conflicts ?? Array.Empty<ConflictInfo>());
        InstalledVersion = installedVersion;
        RequiredVersion = requiredVersion;
    }

    public SessionStatus Status { get; }

    /// <summary>Why the session did not save, in English, or <c>null</c> for <see cref="SessionStatus.Saved"/> and <see cref="SessionStatus.Cancelled"/>.</summary>
    public string? Message { get; }

    /// <summary>The variables that belong to someone else. Empty unless the status is <see cref="SessionStatus.Conflict"/>.</summary>
    public IReadOnlyList<ConflictInfo> Conflicts { get; }

    /// <summary>The warnings of reading and of the last write.</summary>
    public IReadOnlyList<ConfigWarning> Warnings { get; }

    /// <summary>The version of the installed library. Only set for <see cref="SessionStatus.LibraryTooOld"/>.</summary>
    public string? InstalledVersion { get; }

    /// <summary>
    /// What the config needs: a library version such as <c>1.2.0</c>, or the format of the stored data such as
    /// <c>format 2.0.0</c>. Only set for <see cref="SessionStatus.LibraryTooOld"/>.
    /// </summary>
    public string? RequiredVersion { get; }

    public static SessionOutcome Saved(IEnumerable<ConfigWarning> warnings) => new(SessionStatus.Saved, null, warnings);

    public static SessionOutcome Cancelled(IEnumerable<ConfigWarning> warnings) =>
        new(SessionStatus.Cancelled, null, warnings);

    public static SessionOutcome Conflict(IEnumerable<ConflictInfo> conflicts, IEnumerable<ConfigWarning> warnings) =>
        new(SessionStatus.Conflict, StorageMessages.Conflict, warnings, conflicts);

    public static SessionOutcome Failed(string message, IEnumerable<ConfigWarning> warnings) =>
        new(SessionStatus.Failed, message, warnings);

    public static SessionOutcome LibraryTooOld(string message, string installedVersion, string requiredVersion) =>
        new(
            SessionStatus.LibraryTooOld,
            message,
            Array.Empty<ConfigWarning>(),
            installedVersion: installedVersion,
            requiredVersion: requiredVersion
        );
}
