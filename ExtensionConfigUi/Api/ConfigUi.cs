using System;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Show;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage.Host;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Ui.Host;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Api;

/// <summary>Shows the config window, in which the user edits and saves the values of a config.</summary>
public static class ConfigUi
{
    /// <summary>
    /// Shows the config window and waits until the user closes it. The main window of Streamer.bot is locked while the
    /// window is open. Call it only from an action with a manual trigger, such as the test button of the action.
    /// </summary>
    /// <param name="definition">The config, made with <see cref="ConfigBuilder"/>.</param>
    /// <param name="cph">The <c>CPH</c> object of the action.</param>
    /// <returns>
    /// What happened. Expected states such as a conflict or a failed save are a status: the method throws only for a
    /// missing argument. The warnings in the result are also in the log of Streamer.bot.
    /// </returns>
    public static ConfigUiResult Show(ConfigDefinition definition, IInlineInvokeProxy cph)
    {
        Guard.NotNull(definition, nameof(definition));
        var store = new CphVariableStore(cph);

        // Only ShowRunner runs on the window thread, because it catches its errors: an exception there ends Streamer.bot.
        ConfigDescription description = definition.Description;
        var localizer = UiLocalizer.ForWindowsUiCulture();
        var screen = WindowScreen.ForHost(message => WarningLog.Write(store, message));
        using var resolver = new HostAssemblyResolver();
        return WindowThread.Run(() => ShowRunner.Run(description, store, screen, localizer))
            // The thread ended without a result, for example after an abort.
            ?? ShowRunner.Failed(store, new LocalizableText(FailureKeys.ClosedWithoutResult));
    }
}
