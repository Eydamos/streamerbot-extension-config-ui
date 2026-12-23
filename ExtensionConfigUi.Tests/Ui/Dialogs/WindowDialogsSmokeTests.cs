using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.Tests.Json;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Ui.Windows.Support.WindowHarness;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Ui.Dialogs;

/// <summary>
/// Shows each dialog of a session in the config window, the way the library does: the call waits in a nested message loop
/// until a button is pressed. The test presses the button through the automation of WPF, as a screen reader does.
/// </summary>
[TestFixture]
[Apartment(ApartmentState.STA)]
public class WindowDialogsSmokeTests
{
    // Runs the test with an open config window on a window thread, and closes the window also when an assertion fails.
    private static void WithWindow(Action<ConfigWindow> test) =>
        OnWindowThread(() =>
        {
            ConfigWindow window = ShowWindow(NewForm());
            try
            {
                test(window);
            }
            finally
            {
                window.Close();
            }
        });

    private static ConflictView Conflict(bool canKeep) =>
        new("Demo", new[] { new ConfigConflict("demo", "bob.other", "anna.demo") }, canKeep);

    [Test]
    public void ConfirmConflict_WithKeep_HasThreeButtonsAndAnswersWithTheSecond()
    {
        WithWindow(window =>
        {
            List<string> shown = Press(window, "Start fresh");

            ConflictAnswer answer = window.CreateDialogs(English).ConfirmConflict(Conflict(canKeep: true));

            Assert.That(answer, Is.EqualTo(ConflictAnswer.Replace));
            Assert.That(shown, Does.Contain("Keep values").And.Contain("Start fresh").And.Contain("Cancel"));
        });
    }

    [Test]
    public void ConfirmConflict_WithoutKeep_HasNoSecondButton()
    {
        WithWindow(window =>
        {
            List<string> shown = Press(window, "Overwrite");

            ConflictAnswer answer = window.CreateDialogs(English).ConfirmConflict(Conflict(canKeep: false));

            Assert.That(answer, Is.EqualTo(ConflictAnswer.Replace));
            Assert.That(shown, Does.Contain("Cancel").And.Not.Contain("Start fresh").And.Not.Contain("Keep values"));
        });
    }

    [Test]
    public void ConfirmConflict_Cancel_AnswersCancel()
    {
        WithWindow(window =>
        {
            Press(window, "Cancel");

            Assert.That(
                window.CreateDialogs(English).ConfirmConflict(Conflict(canKeep: true)),
                Is.EqualTo(ConflictAnswer.Cancel)
            );
        });
    }

    [TestCase("Discard", true)]
    [TestCase("Keep editing", false)]
    public void ConfirmDiscard_AnswersWithTheButton(string button, bool discard)
    {
        WithWindow(window =>
        {
            Press(window, button);

            Assert.That(window.CreateDialogs(English).ConfirmDiscard(), Is.EqualTo(discard));
        });
    }

    [Test]
    public void Escape_ClosesTheDialogWithTheSafeAnswer()
    {
        WithWindow(window =>
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            timer.Tick += (_, _) =>
            {
                timer.Stop();
                var focused = (UIElement)Keyboard.FocusedElement;
                focused.RaiseEvent(
                    new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(focused)!, 0, Key.Escape)
                    {
                        RoutedEvent = Keyboard.PreviewKeyDownEvent,
                    }
                );
                // If the dialog stays open, the other button ends the test, so it fails instead of waiting for good.
                Press(window, "Discard");
            };
            window.Activate();
            timer.Start();

            Assert.That(window.CreateDialogs(English).ConfirmDiscard(), Is.False);
        });
    }

    [Test]
    public void ShowBackupInfo_HasOnlyOk()
    {
        WithWindow(window =>
        {
            List<string> shown = Press(window, "OK");

            window.CreateDialogs(English).ShowBackupInfo("demo", "demo_backup");

            Assert.That(shown, Has.Count.EqualTo(1));
            Assert.That(shown[0], Is.EqualTo("OK"));
        });
    }
}
