using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Json;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Notices;
using NUnit.Framework;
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
    // The thread of a window has no synchronization context until its first message loop. Waiting for a dialog needs one.
    private static void OnWindowThread(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                SynchronizationContext.SetSynchronizationContext(
                    new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher)
                );
                action();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.That(thread.Join(TimeSpan.FromSeconds(60)), Is.True, "the window thread did not finish");
        if (failure is not null)
        {
            throw new AssertionException("The window failed: " + failure, failure);
        }
    }

    private static ConfigFormViewModel NewForm()
    {
        ExtensionConfigUi.Model.Containers.ConfigDescription description = ValuesTestData.Description;
        return FormLoader.Load(
            description,
            new ConfigStorage(new FakeVariableStore()).Read(description),
            StartValues.Defaults,
            English,
            () => { },
            () => { }
        );
    }

    [Test]
    public void TheWindow_OpensWithoutAnApplication_AndShowsTheTitleAndTheButtons()
    {
        OnWindowThread(() =>
        {
            Assert.That(System.Windows.Application.Current, Is.Null, "the test must run without an application");
            ConfigFormViewModel form = NewForm();
            var window = new ConfigWindow(form);

            window.Show();
            window.UpdateLayout();

            Assert.That(window.Title, Is.EqualTo("Demo"));
            Assert.That(window.DataContext, Is.SameAs(form));
            Assert.That(window.IsVisible, Is.True);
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
            var window = new ConfigWindow(form);
            window.Show();

            Assert.That(window.InputBindings, Has.Count.EqualTo(2), "Ctrl+S and Esc");
            form.SaveCommand.Execute(null);

            Assert.That(saved, Is.EqualTo(1));
            window.Close();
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

            var window = new ConfigWindow(form);
            window.Show();
            window.UpdateLayout();

            Button save = Descendants<Button>(window).Single(button => Equals(button.Content, form.SaveText));
            Rect bounds = save.TransformToAncestor(window)
                .TransformBounds(new Rect(0, 0, save.ActualWidth, save.ActualHeight));

            Assert.That(bounds.Bottom, Is.LessThanOrEqualTo(window.ActualHeight));
            window.Close();
        });
    }

    private static IEnumerable<T> Descendants<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (int index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(parent, index);
            if (child is T match)
            {
                yield return match;
            }

            foreach (T descendant in Descendants<T>(child))
            {
                yield return descendant;
            }
        }
    }

    [Test]
    public void TheWindow_RejectsNoForm()
    {
        OnWindowThread(() => Assert.Throws<ArgumentNullException>(() => _ = new ConfigWindow(null!)));
    }
}
