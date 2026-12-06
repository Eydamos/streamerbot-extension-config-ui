using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Storage;

namespace ExtensionConfigUi.Api.Results;

/// <summary>What happened in the config window. Expected states are a status, they never throw.</summary>
public sealed class ConfigUiResult
{
    internal ConfigUiResult(
        ConfigUiStatus status,
        string? message,
        IEnumerable<ConfigWarning> warnings,
        IEnumerable<ConfigConflict> conflicts,
        string? installedVersion,
        string? requiredVersion
    )
    {
        Status = status;
        Message = message;
        Warnings = ReadOnlyLists.Copy(warnings);
        Conflicts = ReadOnlyLists.Copy(conflicts);
        InstalledVersion = installedVersion;
        RequiredVersion = requiredVersion;
    }

    public ConfigUiStatus Status { get; }

    internal static ConfigUiResult Saved(IEnumerable<ConfigWarning> warnings) =>
        new(ConfigUiStatus.Saved, null, warnings, Array.Empty<ConfigConflict>(), null, null);

    internal static ConfigUiResult Cancelled(IEnumerable<ConfigWarning> warnings) =>
        new(ConfigUiStatus.Cancelled, null, warnings, Array.Empty<ConfigConflict>(), null, null);

    internal static ConfigUiResult Conflict(
        IEnumerable<ConfigConflict> conflicts,
        IEnumerable<ConfigWarning> warnings
    ) => new(ConfigUiStatus.Conflict, StorageMessages.Conflict, warnings, conflicts, null, null);

    internal static ConfigUiResult Failed(string message, IEnumerable<ConfigWarning> warnings) =>
        new(ConfigUiStatus.Failed, message, warnings, Array.Empty<ConfigConflict>(), null, null);

    internal static ConfigUiResult LibraryTooOld(string message, string installedVersion, string requiredVersion) =>
        new(
            ConfigUiStatus.LibraryTooOld,
            message,
            Array.Empty<ConfigWarning>(),
            Array.Empty<ConfigConflict>(),
            installedVersion,
            requiredVersion
        );

    /// <summary><c>true</c> if the user saved.</summary>
    public bool IsSaved => Status == ConfigUiStatus.Saved;

    /// <summary>
    /// Why the window did not save, in English. It is set for <see cref="ConfigUiStatus.Conflict"/>,
    /// <see cref="ConfigUiStatus.Failed"/> and <see cref="ConfigUiStatus.LibraryTooOld"/>, else it is <c>null</c>.
    /// </summary>
    public string? Message { get; }

    /// <summary>What is wrong with the stored config but did not stop the window. The library logged them too.</summary>
    public IReadOnlyList<ConfigWarning> Warnings { get; }

    /// <summary>The variables that belong to another extension. Empty unless the status is <see cref="ConfigUiStatus.Conflict"/>.</summary>
    public IReadOnlyList<ConfigConflict> Conflicts { get; }

    /// <summary>The version of the installed library. Only set for <see cref="ConfigUiStatus.LibraryTooOld"/>.</summary>
    public string? InstalledVersion { get; }

    /// <summary>
    /// What the config needs: a library version such as <c>1.2.0</c>, or the format of the stored data such as
    /// <c>format 2.0.0</c>. Only set for <see cref="ConfigUiStatus.LibraryTooOld"/>.
    /// </summary>
    public string? RequiredVersion { get; }

    public override string ToString() => Message is null ? Status.ToString() : Status + ": " + Message;
}
