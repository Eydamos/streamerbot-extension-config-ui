using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.Flow.Show;

/// <summary>Shows the windows of <see cref="ShowRunner"/>. Tests replace it, so the flow runs without WPF.</summary>
internal interface IConfigScreen
{
    /// <summary>
    /// Shows what the state of the session needs and waits until the user closes it. A session without a result gets the
    /// config window, which starts the session with the dialogs of the window. A session that ended with
    /// <see cref="ConfigUiStatus.LibraryTooOld"/> or <see cref="ConfigUiStatus.Failed"/> gets a message. Any other session
    /// gets nothing.
    /// </summary>
    void Show(ConfigSession session, UiLocalizer localizer);
}
