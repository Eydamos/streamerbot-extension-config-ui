using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Host;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.Flow.Show;

/// <summary>
/// Shows a config and returns the result. The session checks the version of the library and reads. Then the runner shows
/// the message that the library is too old, or the config window with the session in it. It runs on the thread of the
/// window and waits until the window closes.
/// </summary>
/// <remarks>
/// It throws only for a missing argument. An error while a window shows becomes <see cref="ConfigUiStatus.Failed"/> and is
/// logged once, unless the session already ended: saved values stay saved.
/// </remarks>
internal static class ShowRunner
{
    public static ConfigUiResult Run(
        ConfigDescription description,
        IVariableStore store,
        IConfigScreen screen,
        UiLocalizer localizer
    ) => Run(description, store, screen, localizer, LibraryVersion.Installed);

    internal static ConfigUiResult Run(
        ConfigDescription description,
        IVariableStore store,
        IConfigScreen screen,
        UiLocalizer localizer,
        SemanticVersion installed
    )
    {
        Guard.NotNull(description, nameof(description));
        Guard.NotNull(store, nameof(store));
        Guard.NotNull(screen, nameof(screen));
        Guard.NotNull(localizer, nameof(localizer));
        Guard.NotNull(installed, nameof(installed));
        var storage = new ConfigStorage(store);
        ConfigSession? session = null;
        ConfigUiResult? ended = null;
        bool ran = HostCall.TryRun(
            () =>
            {
                if (ConfigSession.TryOpen(description, storage, localizer, installed, out session, out ended))
                {
                    screen.Show(session, localizer);
                }
                else
                {
                    screen.ShowEnded(ended, localizer);
                }
            },
            out string error
        );

        // An error after the end of the session is logged, but the outcome stays: saved values stay saved.
        string? problem = ran ? null : ShowMessages.WindowFailed(error);
        ConfigUiResult? outcome = session?.Outcome ?? ended;
        if (outcome is null)
        {
            string message = problem ?? ShowMessages.ClosedWithoutResult;

            // The error window needs a working window system, so it can fail like the config window. The error is logged below.
            HostCall.TryRun(
                () => screen.ShowEnded(ConfigUiResult.Failed(message, Array.Empty<ConfigWarning>()), localizer),
                out _
            );
            return Failed(store, message);
        }

        if (problem is not null)
        {
            WarningLog.Write(store, problem);
        }

        return outcome;
    }

    public static ConfigUiResult Failed(IVariableStore store, string message)
    {
        WarningLog.Write(store, message);
        return ConfigUiResult.Failed(message, Array.Empty<ConfigWarning>());
    }
}
