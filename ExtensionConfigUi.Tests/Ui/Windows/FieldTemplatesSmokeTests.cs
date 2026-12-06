using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using ExtensionConfigUi.Ui.Behaviors;
using ExtensionConfigUi.Ui.Controls.Inputs;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
using ExtensionConfigUi.ViewModels.Fields.Temporal;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using Wpf.Ui.Controls;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;
using TextBlock = System.Windows.Controls.TextBlock;

namespace ExtensionConfigUi.Tests.Ui.Windows;

/// <summary>
/// Opens the window with one field of every type and looks at what is shown. A field without a template would show the name of
/// its view model as text. A wrong binding does not throw, WPF writes it to the trace, so the test listens to the trace.
/// </summary>
[TestFixture]
public class FieldTemplatesSmokeTests
{
    private static readonly string[] _inputKinds = { "NumberBox", "ComboBox", "DropDownBox", "TextBox" };

    private sealed class BindingErrors : TraceListener
    {
        public List<string> Messages { get; } = new();

        public override void Write(string? message) => Messages.Add(message ?? string.Empty);

        public override void WriteLine(string? message) => Messages.Add(message ?? string.Empty);
    }

    private static ConfigDefinition AllFieldTypes() =>
        ConfigBuilder
            .Create("anna", "all_types")
            .Text("name", f => f.Label("Text").Help("Help text.").Default("Anna"))
            .Text("notes", f => f.Label("Multiline").Multiline(4).Optional())
            .Integer("count", f => f.Label("Whole").Min(1).Max(100).Step(1).Default(10))
            .Integer("port", f => f.Label("No slider").Min(1).Max(65535).NoSlider().Default(8080))
            .Decimal("volume", f => f.Label("Decimal").Min(0).Max(1).Step(0.1m).Default(0.5m))
            .Bool("enabled", f => f.Label("Toggle").Default(true))
            .Bool("verbose", f => f.Label("Check box").AsCheckbox())
            .Choice("mode", f => f.Label("Choice").Option("a", "A").Option("b", "B").Optional())
            .MultiChoice("tags", f => f.Label("Multi").Option("a", "A").Option("b", "B").Default("a"))
            .MultiChoice("days", f =>
                f.Label("List")
                    .AsList()
                    .Option("a", "A")
                    .Option("b", "B")
                    .Option("c", "C")
                    .Option("d", "D")
                    .Option("e", "E")
                    .Option("f", "F")
                    .Option("g", "G")
                    .Option("h", "H")
                    .Optional()
            )
            .Time("start", f => f.Label("Time").Default(new TimeSpan(18, 30, 0)))
            .Date("day", f => f.Label("Date").Default(new DateTime(2026, 12, 24)))
            .DateTime("when", f => f.Label("Date and time").Default(new DateTime(2026, 12, 24, 18, 30, 0)))
            .Duration("cooldown", f => f.Label("Duration").AllowDays().Default(TimeSpan.FromMinutes(5)))
            .Build();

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

    private static IEnumerable<T> Descendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        for (int index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(root, index);
            if (child is T match)
            {
                yield return match;
            }

            foreach (T inner in Descendants<T>(child))
            {
                yield return inner;
            }
        }
    }

    // The text of the closed field: the text block next to the symbol in the button.
    private static string ClosedText(DropDownBox box) =>
        Descendants<TextBlock>(Descendants<ToggleButton>(box).First()).First().Text;

    private static (ConfigWindow Window, ConfigFormViewModel Form, List<string> Errors) Open()
    {
        var errors = new BindingErrors();
        PresentationTraceSources.DataBindingSource.Listeners.Add(errors);
        PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;
        ExtensionConfigUi.Model.Containers.ConfigDescription description = AllFieldTypes().Description;
        ConfigFormViewModel form = FormLoader.Load(
            description,
            new ConfigStorage(new FakeVariableStore()).Read(description),
            StartValues.Stored,
            English,
            () => { },
            () => { }
        );
        var window = new ConfigWindow(form);
        window.Show();
        window.UpdateLayout();
        return (window, form, errors.Messages);
    }

    [Test]
    public void EveryTypeOfField_IsShownByATemplateNotAsTheNameOfItsViewModel()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, List<string> errors) = Open();

            string[] texts = Descendants<TextBlock>(window).Select(block => block.Text).ToArray();

            Assert.That(texts.Where(text => text.Contains("ExtensionConfigUi.ViewModels")), Is.Empty);
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));
            Assert.That(
                texts,
                Does.Contain("Text").And.Contain("Whole").And.Contain("Date and time").And.Contain("Duration")
            );
            window.Close();
        });
    }

    [Test]
    public void TheControls_AreTheOnesOfTheTypes()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            Assert.That(
                Descendants<Slider>(window).Count(slider => slider.IsVisible),
                Is.EqualTo(2),
                "the whole number with limits and the decimal one, not the one with NoSlider"
            );
            Assert.That(Descendants<ToggleSwitch>(window).Count(), Is.EqualTo(1), "the check box has its own control");
            Assert.That(Descendants<System.Windows.Controls.CheckBox>(window).Count(), Is.GreaterThanOrEqualTo(1));
            Assert.That(Descendants<System.Windows.Controls.ComboBox>(window).Count(), Is.EqualTo(1));
            Assert.That(Descendants<DateDropDown>(window).Count(), Is.EqualTo(2), "date, and date and time");
            Assert.That(
                Descendants<DropDownBox>(window).Count(),
                Is.EqualTo(3),
                "two calendars and the multiple choice that is not a list"
            );
            Assert.That(
                Descendants<NumberBox>(window).Count(),
                Is.EqualTo(8),
                "hours and minutes twice, days, hours, minutes and seconds"
            );
            window.Close();
        });
    }

    [Test]
    public void TheCheckBox_KeepsTheStyleOfWpfUi()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            // A style that is set on the check box itself replaces the style of Wpf.Ui, the box then looks like a plain white square.
            foreach (System.Windows.Controls.CheckBox box in Descendants<System.Windows.Controls.CheckBox>(window))
            {
                Assert.That(
                    box.ReadLocalValue(FrameworkElement.StyleProperty),
                    Is.EqualTo(DependencyProperty.UnsetValue)
                );
            }

            window.Close();
        });
    }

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
            var window = new ConfigWindow(form);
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
    public void EveryOneLineInput_IsAsHighAsTheButtonForEmptyingAField()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            var heights = new List<(string Kind, double Height)>();
            heights.AddRange(
                Descendants<NumberBox>(window)
                    .Where(box => box.IsVisible)
                    .Select(box => ("NumberBox", box.ActualHeight))
            );
            heights.AddRange(
                Descendants<System.Windows.Controls.ComboBox>(window)
                    .Where(box => box.IsVisible)
                    .Select(box => ("ComboBox", box.ActualHeight))
            );
            heights.AddRange(
                Descendants<DropDownBox>(window)
                    .Select(box => ("DropDownBox", Descendants<ToggleButton>(box).First().ActualHeight))
            );
            heights.AddRange(
                Descendants<Wpf.Ui.Controls.TextBox>(window)
                    .Where(box => box.IsVisible && box is not NumberBox && !box.AcceptsReturn)
                    .Select(box => ("TextBox", box.ActualHeight))
            );

            Assert.That(heights.Select(entry => entry.Kind).Distinct(), Is.EquivalentTo(_inputKinds));
            foreach ((string kind, double height) in heights)
            {
                Assert.That(height, Is.EqualTo(32).Within(0.5), kind + " is not 32 high");
            }

            window.Close();
        });
    }

    [Test]
    public void TheTextOfAnInput_IsNotCutOff()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();
            window.UpdateLayout();

            foreach (NumberBox box in Descendants<NumberBox>(window).Where(box => box.IsVisible))
            {
                ScrollContentPresenter text = Descendants<ScrollContentPresenter>(box).First();
                Assert.That(text.ActualWidth, Is.GreaterThanOrEqualTo(24), "room for two digits in a number box");
            }

            foreach (
                System.Windows.Controls.ComboBox box in Descendants<System.Windows.Controls.ComboBox>(window)
                    .Where(box => box.IsVisible)
            )
            {
                ContentPresenter host = Descendants<ContentPresenter>(box)
                    .First(presenter => Descendants<TextBlock>(presenter).Any());
                TextBlock text = Descendants<TextBlock>(host).First();
                Assert.That(
                    host.ActualHeight,
                    Is.GreaterThanOrEqualTo(text.ActualHeight),
                    "the text of a choice fits in its box"
                );
            }

            window.Close();
        });
    }

    // Where the line of text in an input starts and ends, measured from the top edge of the input.
    private static (double Top, double Bottom) TextLine(TextBlock text, Visual input)
    {
        Rect bounds = text.TransformToAncestor(input).TransformBounds(new Rect(text.RenderSize));
        return (bounds.Top, bounds.Bottom);
    }

    [Test]
    public void TheTextOfEveryOneLineInput_IsAtTheSameHeightInTheMiddleOfTheInput()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();
            foreach (
                System.Windows.Controls.ComboBox box in Descendants<System.Windows.Controls.ComboBox>(window)
                    .Where(box => box.IsVisible)
            )
            {
                box.SelectedIndex = 0;
            }

            window.UpdateLayout();

            var lines = new List<(string Kind, double Top, double Bottom)>();
            foreach (
                Wpf.Ui.Controls.TextBox box in Descendants<Wpf.Ui.Controls.TextBox>(window)
                    .Where(box => box.IsVisible && !box.AcceptsReturn)
            )
            {
                Rect line = box.GetRectFromCharacterIndex(0);
                lines.Add((box is NumberBox ? "NumberBox" : "TextBox", line.Top, line.Bottom));
            }

            foreach (
                System.Windows.Controls.ComboBox box in Descendants<System.Windows.Controls.ComboBox>(window)
                    .Where(box => box.IsVisible)
            )
            {
                (double top, double bottom) = TextLine(
                    Descendants<TextBlock>(box).First(block => block.Text.Length > 0),
                    box
                );
                lines.Add(("ComboBox", top, bottom));
            }

            foreach (DropDownBox box in Descendants<DropDownBox>(window))
            {
                ToggleButton toggle = Descendants<ToggleButton>(box).First();
                (double top, double bottom) = TextLine(Descendants<TextBlock>(toggle).First(), toggle);
                lines.Add(("DropDownBox", top, bottom));
            }

            Assert.That(lines.Select(line => line.Kind).Distinct(), Is.EquivalentTo(_inputKinds));
            double firstTop = lines[0].Top;
            foreach ((string kind, double top, double bottom) in lines)
            {
                Assert.That(
                    top,
                    Is.EqualTo(firstTop).Within(0.5),
                    "the text of a " + kind + " starts at another height"
                );
                Assert.That(
                    (top + bottom) / 2,
                    Is.EqualTo(16).Within(1),
                    "the text of a " + kind + " is not in the middle"
                );
            }

            window.Close();
        });
    }

    [Test]
    public void TheButtonOfAMultilineText_IsNextToTheTextBox_WithItsTopEdgeAtTheTopOfTheBox()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open();
            var notes = (TextFieldViewModel)form.Fields.Single(field => field.Key == "notes");
            notes.Value = string.Join(Environment.NewLine, Enumerable.Repeat("line", 30));
            window.UpdateLayout();

            Wpf.Ui.Controls.TextBox box = Descendants<Wpf.Ui.Controls.TextBox>(window).Single(box => box.AcceptsReturn);
            ScrollViewer scroller = Descendants<ScrollViewer>(window).Single(viewer => viewer.Content == box);
            var panel = (DockPanel)VisualTreeHelper.GetParent(scroller);
            Wpf.Ui.Controls.Button button = Descendants<Wpf.Ui.Controls.Button>(panel)
                .Single(button => button.ToolTip as string == "Clear");
            Rect buttonBounds = button.TransformToAncestor(panel).TransformBounds(new Rect(button.RenderSize));
            Rect boxBounds = scroller.TransformToAncestor(panel).TransformBounds(new Rect(scroller.RenderSize));

            Assert.That(button.IsVisible, Is.True);
            Assert.That(
                buttonBounds.Top,
                Is.EqualTo(boxBounds.Top).Within(0.5),
                "the top edges are at the same height"
            );
            Assert.That(buttonBounds.Left - boxBounds.Right, Is.EqualTo(8).Within(0.5), "the gap of the other fields");
            window.Close();
        });
    }

    [Test]
    public void NoTextBox_HasAClearButtonOfItsOwn()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            // The text boxes and number boxes of Wpf.Ui show their own clear button while they have the focus. The optional fields have one button of their own.
            var boxes = Descendants<Wpf.Ui.Controls.TextBox>(window).ToList();
            Assert.That(boxes.OfType<NumberBox>(), Is.Not.Empty);
            Assert.That(boxes.Where(box => box is not NumberBox), Is.Not.Empty);
            Assert.That(boxes.Where(box => box.ClearButtonEnabled), Is.Empty);
            window.Close();
        });
    }

    [Test]
    public void TheArrowOfAChoice_LooksLikeTheArrowOfAMultipleChoice()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();
            // The behavior changes the arrow when the combo box is loaded. WPF raises Loaded through the dispatcher.
            window.Dispatcher.Invoke(() => { }, DispatcherPriority.Background);
            SymbolIcon choiceArrow = Descendants<SymbolIcon>(
                    Descendants<System.Windows.Controls.ComboBox>(window).First()
                )
                .Single(icon => icon.Name == "ChevronIcon");
            SymbolIcon multiChoiceArrow = Descendants<DropDownBox>(window)
                .Select(box => Descendants<SymbolIcon>(box).First())
                .First(icon => icon.Symbol == SymbolRegular.ChevronDown24);

            Assert.That(choiceArrow.Symbol, Is.EqualTo(multiChoiceArrow.Symbol));
            Assert.That(choiceArrow.FontSize, Is.EqualTo(multiChoiceArrow.FontSize));
            Assert.That(
                ((SolidColorBrush)choiceArrow.Foreground).Color,
                Is.EqualTo(((SolidColorBrush)multiChoiceArrow.Foreground).Color)
            );
            window.Close();
        });
    }

    [Test]
    public void EveryOptionalField_HasAButtonForEmptyingIt()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            var buttons = Descendants<Wpf.Ui.Controls.Button>(window)
                .Where(button => button.ToolTip as string == "Clear" && button.IsVisible)
                .ToList();

            // The optional fields of the test config: the multiline text, the choice and the multiple choice as a list. The others are required.
            Assert.That(buttons, Has.Count.EqualTo(3));
            Assert.That(
                buttons.All(button => button.Width == 32 && button.Height == 32),
                Is.True,
                "the buttons are square"
            );
            window.Close();
        });
    }

    [Test]
    public void ClearingTheMultilineText_EmptiesTheText()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open();
            var notes = (TextFieldViewModel)form.Fields.Single(field => field.Key == "notes");
            notes.Value = "some text";

            notes.ClearCommand.Execute(null);

            Assert.That(notes.Value, Is.Empty);
            window.Close();
        });
    }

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

    [Test]
    public void TheNumbersOfATime_StopAtTheLimitsOfTheRules()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            var maxima = Descendants<NumberBox>(window).Select(box => box.Maximum).ToList();

            Assert.That(
                maxima.Count(maximum => maximum == 59),
                Is.EqualTo(4),
                "minutes of two times and minutes and seconds of the duration"
            );
            Assert.That(
                maxima.Count(maximum => maximum == 23),
                Is.EqualTo(3),
                "hours of two times and hours of the duration with days"
            );
            window.Close();
        });
    }

    [Test]
    public void ANumberBoxOfATime_WritesTheNumberToTheView_AndAnEmptyBoxIsEmpty()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open();
            var start = (TimeFieldViewModel)form.Fields.Single(field => field.Key == "start");
            NumberBox hours = Descendants<NumberBox>(window).First(box => box.Value == 18);

            hours.Value = 7;
            Assert.That(start.Time.Hours, Is.EqualTo(7L));
            hours.Value = null;

            Assert.That(start.Time.Hours, Is.Null);
            window.Close();
        });
    }

    [Test]
    public void AMultilineText_IsLimitedInHeightAndShowsAScrollBar()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            var limited = Descendants<ScrollViewer>(window)
                .Where(scroller =>
                    Math.Abs(scroller.MaxHeight - ((10 * 21) + 14)) < 0.1
                    && scroller.VerticalScrollBarVisibility == ScrollBarVisibility.Auto
                )
                .ToList();

            Assert.That(limited, Has.Count.EqualTo(1), "only the multiline text");
            Assert.That(limited[0].MaxHeight, Is.EqualTo((10 * 21) + 14), "10 lines for 4 lines of the author");
            window.Close();
        });
    }

    [Test]
    public void TheValuesOfTheFieldsAreShown()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open();

            var texts = Descendants<Wpf.Ui.Controls.TextBox>(window).Select(box => box.Text).ToList();

            Assert.That(texts, Does.Contain("Anna").And.Contain("10").And.Contain("8080").And.Contain("0.5"));
            Assert.That(texts, Does.Contain("18").And.Contain("30"), "the time shows hours and minutes");
            Assert.That(form.Fields.OfType<NumberFieldViewModel>().First().InputText, Is.EqualTo("10"));
            window.Close();
        });
    }

    [Test]
    public void LeavingAField_ShowsItsError()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open();
            NumberFieldViewModel count = form
                .Fields.OfType<NumberFieldViewModel>()
                .First(field => field.Key == "count");

            count.InputText = "abc";
            Assert.That(count.Error, Is.Null, "no error before the user left the field");
            count.Touch();

            Assert.That(count.ErrorText, Is.EqualTo("Enter a whole number."));
            window.UpdateLayout();
            Assert.That(Descendants<TextBlock>(window).Any(block => block.Text == "Enter a whole number."), Is.True);
            window.Close();
        });
    }

    [Test]
    public void AFieldWithoutHelpText_ShowsNoEmptyLine()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();
            object hidden = window.FindResource("HiddenIfEmpty");

            var empty = Descendants<TextBlock>(window)
                .Where(block => block.Style == hidden && block.Text.Length == 0)
                .ToList();

            Assert.That(empty, Is.Not.Empty, "most fields have no help text and no error");
            Assert.That(empty.All(block => !block.IsVisible), Is.True);
            window.Close();
        });
    }

    [Test]
    public void LeavingAFieldWithTheKeyboard_ShowsItsError()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open();
            NumberFieldViewModel count = form
                .Fields.OfType<NumberFieldViewModel>()
                .First(field => field.Key == "count");
            count.InputText = "abc";
            var boxes = Descendants<Wpf.Ui.Controls.TextBox>(window).ToList();
            Wpf.Ui.Controls.TextBox countBox = boxes.First(box => box.Text == "abc");
            Wpf.Ui.Controls.TextBox otherBox = boxes.First(box => box.Text == "Anna");

            countBox.Focus();
            Keyboard.Focus(countBox);
            Assert.That(count.IsTouched, Is.False, "the focus is still in the field");
            Keyboard.Focus(otherBox);

            Assert.That(count.IsTouched, Is.True);
            Assert.That(count.ErrorText, Is.Not.Null);
            window.Close();
        });
    }

    [Test]
    public void AnInactiveField_IsShownDisabled()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open();

            form.Fields.First(field => field.Key == "name").IsActive = false;
            window.UpdateLayout();

            Assert.That(
                Descendants<StackPanel>(window)
                    .Any(panel => !panel.IsEnabled && panel.DataContext is TextFieldViewModel),
                Is.True
            );
            window.Close();
        });
    }
}
