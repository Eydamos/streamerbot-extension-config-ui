using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.Flow.Show;

/// <summary>Shows the windows of <see cref="ShowRunner"/>. Tests replace it, so the flow runs without WPF.</summary>
internal interface IConfigScreen
{
    /// <summary>
    /// Shows the config window, starts the session in it with the dialogs of the window, and waits until the window closes.
    /// </summary>
    void ShowConfig(ConfigSession session, UiLocalizer localizer);

    /// <summary>Tells the user that the library is too old, and waits until the user closes the message.</summary>
    /// <param name="text">The texts in the language of the user.</param>
    /// <param name="installed">The version of the installed library.</param>
    /// <param name="required">The version that the config needs, for example <c>1.2.0</c> or <c>format 2.0.0</c>.</param>
    void ShowLibraryTooOld(UiLocalizer localizer, string installed, string required);
}
