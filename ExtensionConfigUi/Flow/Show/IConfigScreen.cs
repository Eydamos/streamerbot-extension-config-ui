using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.Flow.Show;

/// <summary>Shows the windows of <see cref="ShowRunner"/>. Tests replace it, so the flow runs without WPF.</summary>
internal interface IConfigScreen
{
    /// <summary>
    /// Shows the config window of the session and waits until the user closes it. The window starts the session with its
    /// dialogs.
    /// </summary>
    void Show(ConfigSession session, UiLocalizer localizer);

    /// <summary>
    /// Shows a config that ended before a window: a message for <see cref="ConfigUiStatus.LibraryTooOld"/> or
    /// <see cref="ConfigUiStatus.Failed"/>. Any other result gets nothing.
    /// </summary>
    void ShowEnded(ConfigUiResult result, UiLocalizer localizer);
}
