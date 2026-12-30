using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Library;
using ExtensionConfigUi.ViewModels.Notices;

namespace ExtensionConfigUi.Flow.Session;

/// <summary>
/// The way from opening a config to its result: read, ask about a conflict, show the form, save, close. It knows no WPF. The
/// dialogs go through <see cref="IConfigDialogs"/>, so every path can be tested without a window.
/// </summary>
/// <remarks>
/// <see cref="TryOpen"/> checks the version and reads, without a window. If the config ends there, no session exists and no
/// config window is needed. <see cref="Start"/> runs when the window shows, because the conflict dialog needs it, and gets the dialogs of
/// the window. The window closes when <see cref="Finished"/> comes, and calls <see cref="RequestClose"/> when the user closes
/// it before. Both do nothing before the form exists, and nothing while one of their dialogs is open.
/// </remarks>
internal sealed class ConfigSession
{
    private readonly ConfigDescription _description;
    private readonly ConfigStorage _storage;
    private readonly UiLocalizer _localizer;
    private readonly ReadResult _read;
    private OpenForm? _open;
    private ConflictResolution _resolution = ConflictResolution.None;
    private IReadOnlyList<ConfigWarning> _writeWarnings = Array.Empty<ConfigWarning>();

    // The message of the last failed save. Closing the window then ends with Failed, not with Cancelled.
    private string? _lastFailure;
    private bool _busy;

    private ConfigSession(ConfigDescription description, ConfigStorage storage, UiLocalizer localizer, ReadResult read)
    {
        _description = description;
        _storage = storage;
        _localizer = localizer;
        _read = read;
    }

    /// <summary>
    /// Checks the version that the config needs and reads the variables. If the library is too old, reading fails or the
    /// stored format is too new, there is no session: <paramref name="ended"/> is the result and no config window is needed.
    /// </summary>
    /// <param name="installedLibrary">The version of the installed library, see <see cref="LibraryVersion.Installed"/>.</param>
    public static bool TryOpen(
        ConfigDescription description,
        ConfigStorage storage,
        UiLocalizer localizer,
        SemanticVersion installedLibrary,
        [NotNullWhen(true)] out ConfigSession? session,
        [NotNullWhen(false)] out EndedWithMessage? ended
    )
    {
        Guard.NotNull(description, nameof(description));
        Guard.NotNull(storage, nameof(storage));
        Guard.NotNull(localizer, nameof(localizer));
        Guard.NotNull(installedLibrary, nameof(installedLibrary));
        session = null;
        string installed = installedLibrary.ToString();
        if (LibraryVersion.IsTooOld(installedLibrary, description.RequiredLibrary))
        {
            // Checked before reading: the stored data of a newer config are not for this library.
            string required = description.RequiredLibrary!.ToString();
            ended = TooOld(
                localizer,
                SessionMessages.LibraryTooOld(installed, required),
                installed,
                LocalizableText.Verbatim(required)
            );
            return false;
        }

        ReadResult read = storage.Read(description);
        ended = read.Status switch
        {
            ReadStatus.Failed => new EndedWithMessage(
                ConfigUiResult.Failed(read.Message!, read.Warnings),
                MessageViewModel.Failed(localizer, read.Reason!.In(localizer))
            ),
            ReadStatus.LibraryTooOld => TooOld(
                localizer,
                read.Message!,
                installed,
                new LocalizableText(WindowKeys.RequiredFormat, read.Owners!.NewestFormat!)
            ),
            _ => null,
        };
        if (ended is not null)
        {
            return false;
        }

        session = new ConfigSession(description, storage, localizer, read);
        return true;
    }

    // The required version is English in the result and in the language of the user in the message.
    private static EndedWithMessage TooOld(
        UiLocalizer localizer,
        string message,
        string installed,
        LocalizableText required
    ) =>
        new(
            ConfigUiResult.LibraryTooOld(message, installed, required.In(UiLocalizer.English)),
            MessageViewModel.LibraryTooOld(localizer, installed, required.In(localizer))
        );

    /// <summary>Comes once, when <see cref="Outcome"/> is set after the window opened. The window closes then.</summary>
    public event EventHandler? Finished;

    /// <summary>How the session ended, or <c>null</c> while it runs.</summary>
    public ConfigUiResult? Outcome { get; private set; }

    public bool IsFinished => Outcome is not null;

    /// <summary>The title of the config in the language of the user. The window shows it before the form exists.</summary>
    public string Title => TitleCase.Of(_description, _localizer.Culture);

    /// <summary>
    /// Asks about a conflict and builds the form. Returns the form for the window, or <c>null</c> if the session ended,
    /// for example because the user cancelled the conflict dialog.
    /// </summary>
    /// <param name="dialogs">The dialogs of the window. The session uses them until it ends.</param>
    public ConfigFormViewModel? Start(IConfigDialogs dialogs)
    {
        Guard.NotNull(dialogs, nameof(dialogs));
        if (IsFinished || _open is not null)
        {
            return _open?.Form;
        }

        ReadResult read = _read;
        OwnershipReport owners = read.Owners!;
        if (owners.HasConflict)
        {
            IReadOnlyList<ConfigConflict> conflicts = owners.ToConflicts();
            ConflictResolution? answer = Ask(dialogs, Title, conflicts, canKeep: owners.StoredValues is not null);
            if (answer is null)
            {
                Finish(ConfigUiResult.Conflict(StorageMessages.Conflict, conflicts, read.Warnings));
                return null;
            }

            _resolution = answer.Value;
        }

        // Replacing starts from the defaults, the stored values belong to someone else.
        StartValues start =
            _resolution == ConflictResolution.ReplaceStoredValues ? StartValues.Defaults : StartValues.Stored;
        ConfigFormViewModel form = FormLoader.Load(_description, read, start, _localizer, Save, RequestClose);
        _open = new OpenForm(dialogs, form);
        return form;
    }

    /// <summary>
    /// Checks the form and writes the values. The session ends with <see cref="ConfigUiStatus.Saved"/>. If a field is not
    /// valid, the user cancels a new conflict or writing fails, the form stays open.
    /// </summary>
    public void Save() => RunOnce(SaveForm);

    /// <summary>
    /// Ends the session without saving, after the user confirmed to discard the changes. It ends with
    /// <see cref="ConfigUiStatus.Failed"/> if the last save failed, else with <see cref="ConfigUiStatus.Cancelled"/>.
    /// </summary>
    public void RequestClose() => RunOnce(CloseForm);

    private IEnumerable<ConfigWarning> Warnings => _read.Warnings.Concat(_writeWarnings);

    private void SaveForm(OpenForm open)
    {
        ConfigFormViewModel form = open.Form;
        if (!form.TryBuildValues(out ConfigValues values))
        {
            return;
        }

        if (WriteValues(open, values) is not { } result)
        {
            return;
        }

        _writeWarnings = result.Warnings;
        if (result.Status != WriteStatus.Written)
        {
            _lastFailure = result.Message!;

            form.ShowSaveFailure(result.Reason!.In(_localizer), result.Warnings);
            return;
        }

        // The values are written, so the session ends with Saved also if the backup dialog fails.
        try
        {
            if (result.Backup is { } backup)
            {
                open.Dialogs.ShowBackupInfo(backup.VariableName, backup.BackupName);
            }
        }
        finally
        {
            Finish(ConfigUiResult.Saved(Warnings));
        }
    }

    // Writes the values. If someone took a variable after the window opened, the user answers once. Keeping the stored values
    // makes no sense then, the form holds the input of the user. After the answer, writing does not report a conflict again.
    // Returns null if the user cancelled the answer.
    private WriteResult? WriteValues(OpenForm open, ConfigValues values)
    {
        WriteResult result = _storage.Write(_description, values, _resolution);
        if (result.Status != WriteStatus.Conflict)
        {
            return result;
        }

        ConflictResolution? answer = Ask(open.Dialogs, open.Form.Title, result.Conflicts, canKeep: false);
        if (answer is null)
        {
            return null;
        }

        _resolution = answer.Value;
        return _storage.Write(_description, values, _resolution);
    }

    private void CloseForm(OpenForm open)
    {
        if (open.Form.HasChangesSinceOpen && !open.Dialogs.ConfirmDiscard())
        {
            return;
        }

        Finish(
            _lastFailure is null ? ConfigUiResult.Cancelled(Warnings) : ConfigUiResult.Failed(_lastFailure, Warnings)
        );
    }

    // The resolution for the answer of the user, or null if the user cancelled. Keeping counts only if the dialog offered
    // it, else the foreign content would be lost without a backup.
    private static ConflictResolution? Ask(
        IConfigDialogs dialogs,
        string title,
        IReadOnlyList<ConfigConflict> conflicts,
        bool canKeep
    ) =>
        dialogs.ConfirmConflict(new ConflictView(title, conflicts, canKeep)) switch
        {
            ConflictAnswer.KeepValues when canKeep => ConflictResolution.KeepStoredValues,
            ConflictAnswer.Replace => ConflictResolution.ReplaceStoredValues,
            _ => null,
        };

    private void RunOnce(Action<OpenForm> action)
    {
        if (_busy || IsFinished || _open is null)
        {
            return;
        }

        _busy = true;
        try
        {
            action(_open);
        }
        finally
        {
            _busy = false;
        }
    }

    private void Finish(ConfigUiResult outcome)
    {
        Outcome = outcome;
        Finished?.Invoke(this, EventArgs.Empty);
    }

    // What exists once the form shows: the dialogs and the form, so saving and closing need no check for them.
    private sealed record OpenForm(IConfigDialogs Dialogs, ConfigFormViewModel Form);
}
