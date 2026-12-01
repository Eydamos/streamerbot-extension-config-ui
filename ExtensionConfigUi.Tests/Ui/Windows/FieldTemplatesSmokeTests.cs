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
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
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
            .MultiChoice("days", f => f.Label("List").AsList().Option("x", "X").Option("y", "Y").Optional())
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
            Assert.That(Descendants<CalendarDatePicker>(window).Count(), Is.EqualTo(2), "date, and date and time");
            Assert.That(Descendants<Expander>(window).Count(), Is.EqualTo(1), "the multiple choice that is not a list");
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
