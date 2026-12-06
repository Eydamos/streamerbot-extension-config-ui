using System;
using System.Collections.Generic;
using System.Linq;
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
using ExtensionConfigUi.Ui.Behaviors;
using ExtensionConfigUi.Ui.Controls.Inputs;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
using ExtensionConfigUi.ViewModels.Fields.Temporal;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using Wpf.Ui.Controls;
using static ExtensionConfigUi.Tests.Ui.Windows.FieldTemplatesTestData;
using static ExtensionConfigUi.Tests.Ui.Windows.Support.WindowHarness;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;
using TextBlock = System.Windows.Controls.TextBlock;

namespace ExtensionConfigUi.Tests.Ui.Windows;

/// <summary>Opens the window with one field of every type and uses the calendar, the drop-downs and the mouse wheel.</summary>
[TestFixture]
public class FieldDropDownSmokeTests
{
    private static string ClosedText(DropDownBox box) =>
        Descendants<TextBlock>(Descendants<ToggleButton>(box).First()).First().Text;

    [Test]
    public void ADayThatIsSet_IsShownAsTextInTheClosedField()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open();
            var day = (DateFieldViewModel)form.Fields.Single(field => field.Key == "day");

            day.Date = new DateTime(2027, 3, 5);
            window.UpdateLayout();

            string[] shown = Descendants<DropDownBox>(window).Select(ClosedText).ToArray();
            Assert.That(shown, Does.Contain("3/5/2027"));
            Assert.That(shown, Does.Contain("12/24/2026"), "the day of the date and time field");
            window.Close();
        });
    }

    [Test]
    public void ChoosingADayInTheCalendar_ChangesTheFieldAndTheTextOfTheClosedField()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, List<string> errors) = Open();
            var day = (DateFieldViewModel)form.Fields.Single(field => field.Key == "day");
            DateDropDown dropDown = Descendants<DateDropDown>(window).First();
            DropDownBox box = Descendants<DropDownBox>(dropDown).First();

            box.IsOpen = true;
            var calendar = (System.Windows.Controls.Calendar)box.DropContent!;
            calendar.SelectedDate = new DateTime(2027, 1, 2);
            window.UpdateLayout();

            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));
            Assert.That(day.Date, Is.EqualTo(new DateTime(2027, 1, 2)), "the calendar writes the day to the field");
            Assert.That(box.IsOpen, Is.True, "only a click or Enter closes it, see InputKeyboardTests");
            Assert.That(ClosedText(box), Is.EqualTo("1/2/2027"));
            window.Close();
        });
    }

    [Test]
    public void TheCalendar_BlocksTheDaysOutsideMinAndMax_AndDimsThem()
    {
        OnWindowThread(() =>
        {
            ConfigDescription description = ConfigBuilder
                .Create("anna", "range")
                .Date("day", f =>
                    f.Label("Day")
                        .Min(new DateTime(2026, 12, 5))
                        .Max(new DateTime(2026, 12, 20))
                        .Default(new DateTime(2026, 12, 6))
                )
                .Build()
                .Description;
            ConfigFormViewModel form = FormLoader.Load(
                description,
                new ConfigStorage(new FakeVariableStore()).Read(description),
                StartValues.Stored,
                English,
                () => { },
                () => { }
            );
            var window = new ConfigWindow(form, dark: null);
            window.Show();
            window.UpdateLayout();
            DropDownBox box = Descendants<DropDownBox>(window).First();
            box.IsOpen = true;
            window.UpdateLayout();
            var calendar = (System.Windows.Controls.Calendar)box.DropContent!;

            var days = Descendants<CalendarDayButton>(calendar)
                .Where(button => button.DataContext is DateTime)
                .ToDictionary(button => (DateTime)button.DataContext, button => button);
            CalendarDayButton blocked = days[new DateTime(2026, 12, 2)];
            CalendarDayButton allowed = days[new DateTime(2026, 12, 10)];
            string info =
                $"blackouts={calendar.BlackoutDates.Count}, blocked: out={blocked.IsBlackedOut}, enabled={blocked.IsEnabled}, "
                + $"opacity={blocked.Opacity}, allowed: out={allowed.IsBlackedOut}, opacity={allowed.Opacity}";

            Assert.That(calendar.BlackoutDates.Count, Is.EqualTo(2), info);
            Assert.That(blocked.IsBlackedOut, Is.True, info);
            Assert.That(allowed.IsBlackedOut, Is.False, info);
            Assert.That(blocked.Opacity, Is.LessThan(allowed.Opacity), info);
            Assert.That(blocked.IsHitTestVisible, Is.False, info);
            window.Close();
        });
    }

    [Test]
    public void ADropDown_ClosesWhenTheUserClicksBesideIt_ButNotWhenTheUserClicksInIt()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();
            DropDownBox box = Descendants<DropDownBox>(window).First();
            box.IsOpen = true;
            window.UpdateLayout();

            RaiseMouseDown(window, box.PopupFrame);
            Assert.That(box.IsOpen, Is.True, "a click in the pop-up does not close it");

            RaiseMouseDown(window, window);
            Assert.That(box.IsOpen, Is.False, "a click beside the pop-up closes it");
            window.Close();
        });
    }

    [Test]
    public void ADropDown_ClosesWhenTheWindowIsNotActiveAnyMore()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();
            DropDownBox box = Descendants<DropDownBox>(window).First();
            box.IsOpen = true;

            RaiseDeactivated(window);

            Assert.That(box.IsOpen, Is.False);
            window.Close();
        });
    }

    // The window raises Deactivated from its protected method OnDeactivated. A test cannot ask the system to deactivate the window.
    private static void RaiseDeactivated(Window window) =>
        typeof(Window)
            .GetMethod(
                "OnDeactivated",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
            )!
            .Invoke(window, new object[] { EventArgs.Empty });

    private static void RaiseMouseDown(Window window, UIElement source) =>
        window.RaiseEvent(
            new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
            {
                RoutedEvent = UIElement.PreviewMouseDownEvent,
                Source = source,
            }
        );

    [Test]
    public void AScrollViewerInsideAnother_PassesTheMouseWheelOnWhenItHasNothingToScroll()
    {
        OnWindowThread(() =>
        {
            var inner = new ScrollViewer
            {
                Height = 50,
                Content = new Border { Height = 20 },
            };
            ForwardMouseWheel.SetEnabled(inner, true);
            var outer = new ScrollViewer
            {
                Height = 100,
                Content = new StackPanel
                {
                    Children =
                    {
                        inner,
                        new Border { Height = 600 },
                    },
                },
            };
            var window = new Window
            {
                Content = outer,
                Width = 300,
                Height = 200,
            };
            window.Show();
            window.UpdateLayout();

            inner.RaiseEvent(
                new MouseWheelEventArgs(Mouse.PrimaryDevice, Environment.TickCount, -120)
                {
                    RoutedEvent = UIElement.PreviewMouseWheelEvent,
                    Source = inner,
                }
            );

            window.UpdateLayout();
            window.Dispatcher.Invoke(() => { }, DispatcherPriority.Background);
            Assert.That(outer.VerticalOffset, Is.GreaterThan(0), "the outer scroll viewer moved");
            window.Close();
        });
    }

    [Test]
    public void AScrollViewerThatCanScroll_KeepsTheMouseWheelForItself()
    {
        OnWindowThread(() =>
        {
            var inner = new ScrollViewer
            {
                Height = 50,
                Content = new Border { Height = 400 },
            };
            ForwardMouseWheel.SetEnabled(inner, true);
            var outer = new ScrollViewer
            {
                Height = 100,
                Content = new StackPanel
                {
                    Children =
                    {
                        inner,
                        new Border { Height = 600 },
                    },
                },
            };
            var window = new Window
            {
                Content = outer,
                Width = 300,
                Height = 200,
            };
            window.Show();
            window.UpdateLayout();

            inner.RaiseEvent(
                new MouseWheelEventArgs(Mouse.PrimaryDevice, Environment.TickCount, -120)
                {
                    RoutedEvent = UIElement.PreviewMouseWheelEvent,
                    Source = inner,
                }
            );

            Assert.That(outer.VerticalOffset, Is.EqualTo(0), "the outer scroll viewer did not move");
            ForwardMouseWheel.SetEnabled(inner, false);
            Assert.That(ForwardMouseWheel.GetEnabled(inner), Is.False);
            window.Close();
        });
    }
}
