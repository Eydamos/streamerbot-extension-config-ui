using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Flow.Show;
using ExtensionConfigUi.Tests.Flow.Dialogs;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.Tests.Flow.Show;

/// <summary>
/// A screen without WPF for the tests of <see cref="ShowRunner"/>. Its config window starts the session with
/// <see cref="FakeDialogs"/>, lets <see cref="WhileOpen"/> act in place of a user, and records what was shown.
/// </summary>
internal sealed class FakeScreen : IConfigScreen
{
    public FakeDialogs FakeDialogs { get; } = new();

    /// <summary>What the user does after the form shows. Without it, the window closes without a result.</summary>
    public Action<ConfigSession> WhileOpen { get; set; } = _ => { };

    public Exception? FailOnShow { get; set; }

    public Exception? FailOnTooOld { get; set; }

    public Exception? FailOnError { get; set; }

    public int ShownWindows { get; private set; }

    /// <summary>The versions of each message that the library is too old, as <c>installed -> required</c>.</summary>
    public List<string> TooOld { get; } = new();

    public List<string> Errors { get; } = new();

    public void Show(ConfigSession session, UiLocalizer localizer)
    {
        ConfigUiResult? outcome = session.Outcome;
        switch (outcome?.Status)
        {
            case null:
                if (FailOnShow is not null)
                {
                    throw FailOnShow;
                }

                ShownWindows++;
                if (session.Start(FakeDialogs) is not null)
                {
                    WhileOpen(session);
                }

                break;
            case ConfigUiStatus.LibraryTooOld:
                TooOld.Add(outcome.InstalledVersion + " -> " + outcome.RequiredVersion);
                if (FailOnTooOld is not null)
                {
                    throw FailOnTooOld;
                }

                break;
            case ConfigUiStatus.Failed:
                Errors.Add(outcome.Message!);
                if (FailOnError is not null)
                {
                    throw FailOnError;
                }

                break;
        }
    }
}
