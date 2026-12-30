using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Json;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Notices;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Flow.Session.SessionTestData;
using static ExtensionConfigUi.Tests.Ui.Windows.Support.WindowHarness;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;
using Button = Wpf.Ui.Controls.Button;

namespace ExtensionConfigUi.Tests.Ui.Windows;

/// <summary>
/// Opens the window the way the library does in Streamer.bot: on a thread of its own, without a WPF application. It shows
/// that the XAML of the library loads there, which a normal unit test cannot show.
/// </summary>
[TestFixture]
[Apartment(ApartmentState.STA)]
public class ConfigWindowSmokeTests
{
    [Test]
    public void TheWindow_OpensWithoutAnApplication_AndShowsTheTitleAndTheButtons()
    {
        OnWindowThread(() =>
        {
            Assert.That(System.Windows.Application.Current, Is.Null, "the test must run without an application");
            ConfigFormViewModel form = NewForm();
            ConfigWindow window = ShowWindow(form);

            Assert.That(window.Title, Is.EqualTo("Demo"));
            Assert.That(window.DataContext, Is.SameAs(form));
            Assert.That(window.IsVisible, Is.True);
            window.Close();
        });
    }

    [Test]
    public void TheSaveButton_HasTheAccentColor_AlsoWithoutAnApplication()
    {
        OnWindowThread(() =>
        {
            ConfigFormViewModel form = NewForm();
            ConfigWindow window = ShowWindow(form);

            // Wpf.Ui adds the colors of the primary button to the application. Without them the button has no background.
            Wpf.Ui.Controls.Button save = Descendants<Wpf.Ui.Controls.Button>(window)
                .Single(button => Equals(button.Content, form.SaveText));
            var background = (SolidColorBrush)save.Background;
            Assert.That(background.Color.A, Is.EqualTo(255), "the button has a visible background");
            Assert.That(
                background.Color,
                Is.EqualTo(window.TryFindResource("SystemAccentColorSecondary")),
                "the background is the accent color of the theme"
            );
            window.Close();
        });
    }

    [Test]
    public void TheWindow_RunsTheCommandsOfTheForm()
    {
        OnWindowThread(() =>
        {
            int saved = 0;
            ConfigFormViewModel form = FormLoader.Load(
                ValuesTestData.Description,
                new ConfigStorage(new FakeVariableStore()).Read(ValuesTestData.Description),
                StartValues.Defaults,
                English,
                () => saved++,
                () => { }
            );
            ConfigWindow window = ShowWindow(form);

            Assert.That(window.InputBindings, Has.Count.EqualTo(2), "Ctrl+S and Esc");
            form.SaveCommand.Execute(null);

            Assert.That(saved, Is.EqualTo(1));
            window.Close();
        });
    }

    [Test]
    public void Open_RunsTheSession_FromTheConflictDialogToClosing()
    {
        OnWindowThread(() =>
        {
            FakeVariableStore store = ForeignStore();
            var window = new ConfigWindow(dark: null);
            ConfigSession session = NewSession(store);
            window.Open(session, English);
            Press(window, "Keep values");

            // The form shows after the answer. Closing the window then asks the session, which ends without a dialog.
            window.DataContextChanged += (_, _) => window.Dispatcher.BeginInvoke(new Action(window.Close));
            window.ShowDialog();

            Assert.That(window.DataContext, Is.InstanceOf<ConfigFormViewModel>());
            Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
        });
    }

    // WindowScreen unlocks the main window when a Closing handler sees that the close is not cancelled.
    [Test]
    public void Open_AClosingHandlerSeesTheCancel_WhileTheSessionRuns()
    {
        OnWindowThread(() =>
        {
            var window = new ConfigWindow(dark: null);
            window.Open(NewSession(ForeignStore()), English);
            var cancelled = new List<bool>();
            window.Closing += (_, e) => cancelled.Add(e.Cancel);
            Press(window, "Keep values");
            window.DataContextChanged += (_, _) => window.Dispatcher.BeginInvoke(new Action(window.Close));
            window.ShowDialog();

            // The first close is the one of the user, the second one comes from the finished session.
            Assert.That(cancelled, Has.Count.EqualTo(2));
            Assert.That(cancelled[0], Is.True, "the main window stays locked");
            Assert.That(cancelled[1], Is.False);
        });
    }

    [Test]
    public void Open_ShowsTheTitleWhileTheConflictDialogWaits()
    {
        OnWindowThread(() =>
        {
            var window = new ConfigWindow(dark: null);
            string? title = null;
            ConfigSession session = NewSession(ForeignStore());
            // Cancelling ends the session before a form exists, so this is the title that stood over the dialog.
            session.Finished += (_, _) => title = window.Title;
            window.Open(session, English);
            Press(window, "Cancel");

            window.ShowDialog();

            Assert.That(title, Is.Not.Empty.And.EqualTo(session.Title));
        });
    }

    [Test]
    public void TheWindow_KeepsTheButtonsVisibleWithManyNotices()
    {
        OnWindowThread(() =>
        {
            ConfigFormViewModel form = NewForm();
            for (int number = 0; number < 30; number++)
            {
                form.Notices.Add(new FormNotice(NoticeSeverity.Warning, "Please check the value " + number));
            }

            ConfigWindow window = ShowWindow(form);

            Button save = Descendants<Button>(window).Single(button => Equals(button.Content, form.SaveText));
            Rect bounds = save.TransformToAncestor(window)
                .TransformBounds(new Rect(0, 0, save.ActualWidth, save.ActualHeight));

            Assert.That(bounds.Bottom, Is.LessThanOrEqualTo(window.ActualHeight));
            window.Close();
        });
    }

    [Test]
    public void TheWindow_RejectsNoForm()
    {
        OnWindowThread(() => Assert.Throws<ArgumentNullException>(() => new ConfigWindow(dark: null).ShowForm(null!)));
    }
}
