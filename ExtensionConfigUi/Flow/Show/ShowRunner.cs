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
        UiText text
    ) => Run(description, store, screen, text, LibraryVersion.Installed);

    internal static ConfigUiResult Run(
        ConfigDescription description,
        IVariableStore store,
        IConfigScreen screen,
        UiText text,
        SemanticVersion installed
    )
    {
        Guard.NotNull(screen, nameof(screen));
        var session = new ConfigSession(description, new ConfigStorage(store), text, installed);

        bool ran = HostCall.TryRun(
            () =>
            {
                session.Prepare();
                if (session.Outcome is null)
                {
                    screen.ShowConfig(session, text);
                }
                else if (session.Outcome.Status == SessionStatus.LibraryTooOld)
                {
                    screen.ShowLibraryTooOld(text, session.Outcome.InstalledVersion!, session.Outcome.RequiredVersion!);
                }
                else if (session.Outcome.Status == SessionStatus.Failed)
                {
                    // No window was shown, so without this the user sees nothing.
                    screen.ShowError(text, session.Outcome.Message!);
                }
            },
            out string error
        );

        // An error after the end of the session is logged, but the outcome stays: saved values stay saved.
        SessionOutcome? outcome = session.Outcome;
        string? problem = ran ? null : ShowMessages.WindowFailed(error);
        if (outcome is null)
        {
            string message = problem ?? ShowMessages.ClosedWithoutResult;

            // The error window needs a working window system, so it can fail like the config window. The error is logged by Failed.
            HostCall.TryRun(() => screen.ShowError(text, message), out _);
            return Failed(store, message);
        }

        if (problem is not null)
        {
            WarningLog.Write(store, problem);
        }

        return ResultMapper.Map(outcome);
    }

    /// <summary>A result <see cref="ConfigUiStatus.Failed"/> without a session outcome. The message is logged.</summary>
    public static ConfigUiResult Failed(IVariableStore store, string message)
    {
        WarningLog.Write(store, message);
        return ResultMapper.Map(SessionOutcome.Failed(message, Array.Empty<ConfigWarning>()));
    }
}
