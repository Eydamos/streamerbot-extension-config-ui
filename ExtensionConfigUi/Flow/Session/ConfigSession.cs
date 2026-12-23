using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Storage.Writing;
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
/// <see cref="Prepare"/> reads without a window. <see cref="Start"/> runs when the window shows, because the conflict dialog
/// needs it. The window closes when <see cref="Finished"/> comes, and calls <see cref="RequestClose"/> when the user closes
/// it before. Both do nothing before the form exists, and nothing while one of their dialogs is open.
/// </remarks>
internal sealed class ConfigSession
{
    private readonly ConfigDescription _description;
    private readonly ConfigStorage _storage;
    private readonly UiLocalizer _localizer;
    private readonly IConfigDialogs _dialogs;
    private ReadResult? _read;
    private ConfigFormViewModel? _form;
    private ConflictResolution _resolution = ConflictResolution.None;
    private IReadOnlyList<ConfigWarning> _writeWarnings = Array.Empty<ConfigWarning>();

    // The message of the last failed save. Closing the window then ends with Failed, not with Cancelled.
    private string? _lastFailure;
    private bool _busy;

    public ConfigSession(
        ConfigDescription description,
        ConfigStorage storage,
        UiLocalizer localizer,
        IConfigDialogs dialogs
    )
    {
        _description = Guard.NotNull(description, nameof(description));
        _storage = Guard.NotNull(storage, nameof(storage));
        _localizer = Guard.NotNull(localizer, nameof(localizer));
        _dialogs = Guard.NotNull(dialogs, nameof(dialogs));
    }

    /// <summary>Comes once, when <see cref="Outcome"/> is set. The window closes then.</summary>
    public event EventHandler? Finished;

    /// <summary>How the session ended, or <c>null</c> while it runs.</summary>
    public SessionOutcome? Outcome { get; private set; }

    public bool IsFinished => Outcome is not null;

    /// <summary>The title of the config in the language of the user. The window shows it before the form exists.</summary>
    public string Title => TitleCase.Of(_description, _localizer.Culture);

    /// <summary>
    /// Reads the variables. If reading fails or the stored format is too new, the session ends here and no window is
    /// needed.
    /// </summary>
    public void Prepare()
    {
        ReadResult read = _storage.Read(_description);
        _read = read;
        if (read.Status == ReadStatus.Failed)
        {
            Finish(SessionOutcome.Failed(read.Message!, read.Warnings));
        }
        else if (read.Status == ReadStatus.LibraryTooOld)
        {
            Finish(SessionOutcome.LibraryTooOld(read.Message!, "format " + read.Owners!.NewestFormat));
        }
    }

    /// <summary>
    /// Asks about a conflict and builds the form. Returns the form for the window, or <c>null</c> if the session ended,
    /// for example because the user cancelled the conflict dialog.
    /// </summary>
    public ConfigFormViewModel? Start()
    {
        ReadResult read = _read ?? throw new InvalidOperationException("Prepare must run before Start.");
        if (IsFinished || _form is not null)
        {
            return _form;
        }

        OwnershipReport owners = read.Owners!;
        if (owners.HasConflict)
        {
            var view = new ConflictView(Title, ConflictInfo.ListOf(owners), canKeep: owners.StoredValues is not null);
            ConflictResolution? answer = Ask(view);
            if (answer is null)
            {
                Finish(SessionOutcome.Conflict(view.Conflicts, read.Warnings));
                return null;
            }

            _resolution = answer.Value;
        }

        // Replacing starts from the defaults, the stored values belong to someone else.
        StartValues start =
            _resolution == ConflictResolution.ReplaceStoredValues ? StartValues.Defaults : StartValues.Stored;
        _form = FormLoader.Load(_description, read, start, _localizer, Save, RequestClose);
        return _form;
    }

    /// <summary>
    /// Checks the form and writes the values. The session ends with <see cref="SessionStatus.Saved"/>. If a field is not
    /// valid, the user cancels a new conflict or writing fails, the form stays open.
    /// </summary>
    public void Save() => RunOnce(SaveForm);

    /// <summary>
    /// Ends the session without saving, after the user confirmed to discard the changes. It ends with
    /// <see cref="SessionStatus.Failed"/> if the last save failed, else with <see cref="SessionStatus.Cancelled"/>.
    /// </summary>
    public void RequestClose() => RunOnce(CloseForm);

    private IEnumerable<ConfigWarning> Warnings => _read!.Warnings.Concat(_writeWarnings);

    private void SaveForm(ConfigFormViewModel form)
    {
        if (!form.TryBuildValues(out ConfigValues values))
        {
            return;
        }

        WriteResult result = _storage.Write(_description, values, _resolution);
        if (result.Status == WriteStatus.Conflict)
        {
            // Someone took a variable after the window opened. Keeping the stored values makes no sense now, the form
            // holds the input of the user. After the answer, writing does not report a conflict again.
            ConflictResolution? answer = Ask(new ConflictView(form.Title, result.Conflicts, canKeep: false));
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
            form.ShowSaveFailure(_lastFailure, result.Warnings);
            return;
        }

        if (result.Backup is { } backup)
        {
            _dialogs.ShowBackupInfo(backup.VariableName, backup.BackupName);
        }

        Finish(SessionOutcome.Saved(Warnings));
    }

    private void CloseForm(ConfigFormViewModel form)
    {
        if (form.HasChangesSinceOpen && !_dialogs.ConfirmDiscard())
        {
            return;
        }

        Finish(
            _lastFailure is null ? SessionOutcome.Cancelled(Warnings) : SessionOutcome.Failed(_lastFailure, Warnings)
        );
    }

    // The resolution for the answer of the user, or null if the user cancelled. Keeping counts only if the dialog offered
    // it, else the foreign content would be lost without a backup.
    private ConflictResolution? Ask(ConflictView view) =>
        _dialogs.ConfirmConflict(view) switch
        {
            ConflictAnswer.KeepValues when view.CanKeep => ConflictResolution.KeepStoredValues,
            ConflictAnswer.Replace => ConflictResolution.ReplaceStoredValues,
            _ => null,
        };

    private void RunOnce(Action<ConfigFormViewModel> action)
    {
        if (_busy || IsFinished || _form is null)
        {
            return;
        }

        _busy = true;
        try
        {
            action(_form);
        }
        finally
        {
            _busy = false;
        }
    }

    private void Finish(SessionOutcome outcome)
    {
        Outcome = outcome;
        Finished?.Invoke(this, EventArgs.Empty);
    }
}
