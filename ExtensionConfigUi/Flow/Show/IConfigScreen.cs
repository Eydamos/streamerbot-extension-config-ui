using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Library;

namespace ExtensionConfigUi.Flow.Show;

/// <summary>Shows the windows of <see cref="ShowRunner"/>. Tests replace it, so the flow runs without WPF.</summary>
internal interface IConfigScreen
{
    /// <summary>
    /// Shows the config window of the session and waits until the user closes it. The window starts the session with its
    /// dialogs.
    /// </summary>
    void Show(ConfigSession session, UiLocalizer localizer);

    /// <summary>Shows a message instead of the config window and waits until the user closes it.</summary>
    void ShowMessage(MessageViewModel message);
}
