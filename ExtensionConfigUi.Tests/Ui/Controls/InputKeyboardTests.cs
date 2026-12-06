using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Controls.Inputs;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Fields.Temporal;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Ui.Controls;

/// <summary>The keys in the inputs of the window: what is saved, and what a key closes.</summary>
[TestFixture]
[Apartment(ApartmentState.STA)]
public class InputKeyboardTests
{
    [Test]
    public void TypedNumberOfATime_IsTakenOverBeforeTheShortcutForSaveRuns()
    {
        WithWindow(
            (window, form, _) =>
            {
                Wpf.Ui.Controls.NumberBox minutes = All<NumberPart>(window)
                    .SelectMany(All<Wpf.Ui.Controls.NumberBox>)
                    .Last();
                minutes.Text = "45";

                Press(minutes, Key.S);

                Assert.That(((TimeFieldViewModel)form.Fields[0]).Time.Minutes, Is.EqualTo(45L));
            }
        );
    }

    [Test]
    public void Escape_ClosesOnlyTheOpenPopup()
    {
        WithWindow(
            (window, _, cancelled) =>
            {
                (DropDownBox box, Calendar calendar) = OpenCalendar(window);

                Press(DayButton(calendar, 10), Key.Escape);

                Assert.That(box.IsOpen, Is.False);
                Assert.That(cancelled(), Is.Zero);
            }
        );
    }

    [Test]
    public void ArrowKeys_MoveInTheCalendarAndEnterClosesIt()
    {
        WithWindow(
            (window, form, _) =>
            {
                (DropDownBox box, Calendar calendar) = OpenCalendar(window);

                Press(DayButton(calendar, 10), Key.Right);

                Assert.That(box.IsOpen, Is.True);
                Assert.That(((DateFieldViewModel)form.Fields[1]).Date, Is.EqualTo(new DateTime(2026, 5, 11)));
                Press(DayButton(calendar, 11), Key.Enter);
                Assert.That(box.IsOpen, Is.False);
            }
        );
    }

    [Test]
    public void AClickOnADay_ClosesTheCalendar()
    {
        WithWindow(
            (window, _, _) =>
            {
                (DropDownBox box, Calendar calendar) = OpenCalendar(window);

                DayButton(calendar, 10)
                    .RaiseEvent(
                        new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
                        {
                            RoutedEvent = Mouse.PreviewMouseUpEvent,
                        }
                    );

                Assert.That(box.IsOpen, Is.False);
            }
        );
    }

    private static void WithWindow(Action<ConfigWindow, ConfigFormViewModel, Func<int>> test)
    {
        ConfigDescription description = ConfigBuilder
            .Create("anna", "keys")
            .Time("time", f => f.Label("Time").Default(TimeSpan.FromHours(8)))
            .Date("date", f => f.Label("Date").Default(new DateTime(2026, 5, 10)))
            .Build()
            .Description;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                int cancelled = 0;
                ConfigFormViewModel form = FormLoader.Load(
                    description,
                    new ConfigStorage(new FakeVariableStore()).Read(description),
                    StartValues.Defaults,
                    English,
                    () => { },
                    () => cancelled++
                );
                var window = new ConfigWindow(form, dark: null);
                window.Show();
                window.UpdateLayout();
                test(window, form, () => cancelled);
                window.Close();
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

    private static (DropDownBox, Calendar) OpenCalendar(ConfigWindow window)
    {
        DropDownBox box = All<DateDropDown>(window).SelectMany(All<DropDownBox>).Single();
        var calendar = (Calendar)box.DropContent!;
        box.IsOpen = true;
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        return (box, calendar);
    }

    private static CalendarDayButton DayButton(Calendar calendar, int day) =>
        All<CalendarDayButton>(calendar)
            .First(button => button.DataContext is DateTime date && date == new DateTime(2026, 5, day));

    // The way of a real key: first the preview event, then the event itself, which also runs the key bindings.
    private static void Press(UIElement target, Key key)
    {
        PresentationSource source = PresentationSource.FromVisual(target)!;
        var preview = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key)
        {
            RoutedEvent = Keyboard.PreviewKeyDownEvent,
        };
        target.RaiseEvent(preview);
        if (!preview.Handled)
        {
            target.RaiseEvent(
                new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key) { RoutedEvent = Keyboard.KeyDownEvent }
            );
        }
    }

    private static IEnumerable<T> All<T>(DependencyObject root)
        where T : DependencyObject
    {
        for (int index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(root, index);
            if (child is T match)
            {
                yield return match;
            }

            foreach (T inner in All<T>(child))
            {
                yield return inner;
            }
        }
    }
}
