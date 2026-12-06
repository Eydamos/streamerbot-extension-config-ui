using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Flow.Show;
using ExtensionConfigUi.Tests.Flow.Dialogs;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Library;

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

    /// <summary>The lines of each warning that the library is too old.</summary>
    public IEnumerable<string> TooOld =>
        Messages.Where(message => !message.IsCritical).Select(message => string.Join(" | ", message.Lines));

    /// <summary>The details of each error window.</summary>
    public IEnumerable<string> Errors =>
        Messages.Where(message => message.IsCritical).Select(message => message.Details!);

    private List<MessageViewModel> Messages { get; } = new();

    public void Show(ConfigSession session, UiLocalizer localizer)
    {
        if (FailOnShow is not null)
        {
            throw FailOnShow;
        }

        ShownWindows++;
        if (session.Start(FakeDialogs) is not null)
        {
            WhileOpen(session);
        }
    }

    public void ShowMessage(MessageViewModel message)
    {
        Messages.Add(message);
        Exception? failure = message.IsCritical ? FailOnError : FailOnTooOld;
        if (failure is not null)
        {
            throw failure;
        }
    }
}
