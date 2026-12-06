using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Dialogs;

/// <summary>
/// The texts of a dialog with a message and up to two buttons: the dialog that asks to discard the changes, and the dialog
/// that tells about a backup.
/// </summary>
internal sealed class MessageDialogViewModel
{
    private MessageDialogViewModel(string title, string message, string primaryText, string closeText)
    {
        Title = title;
        Message = message;
        PrimaryText = primaryText;
        CloseText = closeText;
    }

    public string Title { get; }

    public string Message { get; }

    /// <summary>The text of the button that confirms, or an empty text if the dialog only closes.</summary>
    public string PrimaryText { get; }

    /// <summary>The text of the button that closes the dialog. It has the focus and Esc.</summary>
    public string CloseText { get; }

    /// <summary>"Discard" confirms, "Keep editing" closes.</summary>
    public static MessageDialogViewModel Discard(UiText text)
    {
        Guard.NotNull(text, nameof(text));
        return new MessageDialogViewModel(
            text.Get(DialogKeys.DiscardTitle),
            text.Get(DialogKeys.DiscardMessage),
            text.Get(DialogKeys.DiscardConfirm),
            text.Get(DialogKeys.DiscardKeepEditing)
        );
    }

    /// <summary>Tells where the old content of the variable was saved. It has only the button "OK".</summary>
    public static MessageDialogViewModel Backup(UiText text, string variableName, string backupName)
    {
        Guard.NotNull(text, nameof(text));
        return new MessageDialogViewModel(
            text.Get(DialogKeys.BackupTitle),
            text.Get(DialogKeys.BackupMessage, variableName, backupName),
            string.Empty,
            text.Get(ButtonKeys.Ok)
        );
    }
}
