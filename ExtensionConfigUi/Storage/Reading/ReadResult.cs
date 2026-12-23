using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.Storage.Reading;

internal enum ReadStatus
{
    /// <summary>The stored state was read. <see cref="ReadResult.Owners"/> says whether the user has to decide.</summary>
    Ready,

    /// <summary>The stored data was written by a newer library. Nothing was read further and nothing may be written.</summary>
    LibraryTooOld,

    /// <summary>The host failed while reading. <see cref="ReadResult.Message"/> says why.</summary>
    Failed,
}

/// <summary>
/// What reading a config found: everything the window needs to show the form and the conflict dialog. The defaults are
/// <c>ConfigValues.Defaults(description)</c>, the caller has the description.
/// </summary>
internal sealed class ReadResult
{
    private ReadResult(
        ReadStatus status,
        LocalizableText? reason,
        OwnershipReport? owners,
        IEnumerable<ConfigWarning> warnings
    )
    {
        Status = status;
        Reason = reason;
        Owners = owners;
        Warnings = ReadOnlyLists.Copy(warnings);
    }

    public ReadStatus Status { get; }

    /// <summary>Why there is no form, for <see cref="ReadStatus.LibraryTooOld"/> and <see cref="ReadStatus.Failed"/>.</summary>
    public LocalizableText? Reason { get; }

    /// <summary>The <see cref="Reason"/> in English, for the log and the result.</summary>
    public string? Message => Reason?.In(UiLocalizer.English);

    /// <summary>
    /// Who owns the two variables, and the stored values. <c>null</c> if the host failed. It decides which values the
    /// form gets: the stored ones if the variable is ours, otherwise the answer of the user.
    /// </summary>
    public OwnershipReport? Owners { get; }

    /// <summary>
    /// True if the values variable has content that is not recognizable. Saving then backs it up first, the form says so.
    /// </summary>
    public bool ValuesUnreadable => Status == ReadStatus.Ready && Owners!.ValuesUnreadable;

    /// <summary>The keys of the fields that are missing in the stored values, to mark them as new.</summary>
    public IReadOnlyList<string> MissingKeys =>
        Status == ReadStatus.Ready && Owners!.StoredValues is { } stored ? stored.MissingKeys : Array.Empty<string>();

    /// <summary>The warnings for the stored values of this extension, already written to the log.</summary>
    public IReadOnlyList<ConfigWarning> Warnings { get; }

    public static ReadResult Ready(OwnershipReport owners, IEnumerable<ConfigWarning> warnings) =>
        new(ReadStatus.Ready, null, owners, warnings);

    public static ReadResult TooOld(OwnershipReport owners) =>
        new(
            ReadStatus.LibraryTooOld,
            new LocalizableText(FailureKeys.LibraryTooOld),
            owners,
            new List<ConfigWarning>()
        );

    public static ReadResult Failure(LocalizableText reason) =>
        new(ReadStatus.Failed, reason, null, new List<ConfigWarning>());
}
