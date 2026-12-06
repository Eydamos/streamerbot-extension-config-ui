using System;
using System.Collections.Generic;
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
using ExtensionConfigUi.ViewModels.Notices;

namespace ExtensionConfigUi.Flow.Session;

/// <summary>
/// The way from opening a config to its result: read, ask about a conflict, show the form, save, close. It knows no WPF. The
/// dialogs go through <see cref="IConfigDialogs"/>, so every path can be tested without a window.
/// </summary>
/// <remarks>
/// <see cref="Prepare"/> checks the version and reads, without a window. <see cref="Start"/> runs when the window shows,
/// because the conflict dialog needs it, and gets the dialogs of the window. The window closes when <see cref="Finished"/> comes, and calls <see cref="RequestClose"/> when the user closes
/// it before. Both do nothing before the form exists, and nothing while one of their dialogs is open.
/// </remarks>
internal sealed class ConfigSession
{
    private readonly ConfigDescription _description;
    private readonly ConfigStorage _storage;
    private readonly UiLocalizer _localizer;
    private readonly SemanticVersion _installedLibrary;
    private ReadResult? _read;
    private OpenForm? _open;
    private ConflictResolution _resolution = ConflictResolution.None;
    private IReadOnlyList<ConfigWarning> _readWarnings = Array.Empty<ConfigWarning>();
    private IReadOnlyList<ConfigWarning> _writeWarnings = Array.Empty<ConfigWarning>();

    // The message of the last failed save. Closing the window then ends with Failed, not with Cancelled.
    private string? _lastFailure;
    private bool _busy;

    /// <param name="installedLibrary">The version of the installed library, see <see cref="LibraryVersion.Installed"/>.</param>
    public ConfigSession(
        ConfigDescription description,
        ConfigStorage storage,
        UiLocalizer localizer,
        SemanticVersion installedLibrary
    )
    {
        _description = Guard.NotNull(description, nameof(description));
        _storage = Guard.NotNull(storage, nameof(storage));
        _localizer = Guard.NotNull(localizer, nameof(localizer));
        _installedLibrary = Guard.NotNull(installedLibrary, nameof(installedLibrary));
    }

    /// <summary>Comes once, when <see cref="Outcome"/> is set. The window closes then.</summary>
    public event EventHandler? Finished;

    /// <summary>How the session ended, or <c>null</c> while it runs.</summary>
    public ConfigUiResult? Outcome { get; private set; }

    public bool IsFinished => Outcome is not null;

    /// <summary>The title of the config in the language of the user. The window shows it before the form exists.</summary>
    public string Title => TitleCase.Of(_description, _localizer.Culture);

    /// <summary>
    /// Ends a session that has no result yet with <see cref="ConfigUiStatus.Failed"/>, for example because the window did not
    /// open. A session that has ended keeps its result.
    /// </summary>
    public void Fail(string message)
    {
        if (!IsFinished)
        {
            Finish(ConfigUiResult.Failed(message, Warnings));
        }
    }

    /// <summary>
    /// Checks the version that the config needs and reads the variables. If the library is too old, reading fails or the
    /// stored format is too new, the session ends here and no config window is needed.
    /// </summary>
    public void Prepare()
    {
        string installed = _installedLibrary.ToString();
        if (LibraryVersion.IsTooOld(_installedLibrary, _description.RequiredLibrary))
        {
            // Checked before reading: the stored data of a newer config are not for this library.
            string required = _description.RequiredLibrary!.ToString();
            Finish(
                ConfigUiResult.LibraryTooOld(SessionMessages.LibraryTooOld(installed, required), installed, required)
            );
            return;
        }

        ReadResult read = _storage.Read(_description);
        _read = read;
        _readWarnings = read.Warnings;
        if (read.Status == ReadStatus.Failed)
        {
            Finish(ConfigUiResult.Failed(read.Message!, read.Warnings));
        }
        else if (read.Status == ReadStatus.LibraryTooOld)
        {
            Finish(ConfigUiResult.LibraryTooOld(read.Message!, installed, "format " + read.Owners!.NewestFormat));
        }
    }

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

        ReadResult read = _read ?? throw new InvalidOperationException("Prepare must run before Start.");

        OwnershipReport owners = read.Owners!;
        if (owners.HasConflict)
        {
            var view = new ConflictView(Title, ConfigConflict.ListOf(owners), canKeep: owners.StoredValues is not null);
            ConflictResolution? answer = Ask(dialogs, view);
            if (answer is null)
            {
                Finish(ConfigUiResult.Conflict(view.Conflicts, read.Warnings));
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

    private IEnumerable<ConfigWarning> Warnings => _readWarnings.Concat(_writeWarnings);

    private void SaveForm(OpenForm open)
    {
        ConfigFormViewModel form = open.Form;
        if (!form.TryBuildValues(out ConfigValues values))
        {
            return;
        }

        WriteResult result = _storage.Write(_description, values, _resolution);
        if (result.Status == WriteStatus.Conflict)
        {
            // Someone took a variable after the window opened. Keeping the stored values makes no sense now, the form
            // holds the input of the user. After the answer, writing does not report a conflict again.
            ConflictResolution? answer = Ask(
                open.Dialogs,
                new ConflictView(form.Title, result.Conflicts, canKeep: false)
            );
            if (answer is null)
            {
                return;
            }

            _resolution = answer.Value;
            result = _storage.Write(_description, values, _resolution);
        }

        _writeWarnings = result.Warnings;
        if (result.Status != WriteStatus.Written)
        {
            _lastFailure = result.Message!;

            // The user reads the reason in the language of the window. Only the text of the host stays as it is.
            form.ShowSaveFailure(
                result.HostError ?? _localizer.Get(NoticeKeys.SaveFailedLibraryTooOld),
                result.Warnings
            );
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
    private static ConflictResolution? Ask(IConfigDialogs dialogs, ConflictView view) =>
        dialogs.ConfirmConflict(view) switch
        {
            ConflictAnswer.KeepValues when view.CanKeep => ConflictResolution.KeepStoredValues,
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
