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

/// <summary>
/// Opens the window with one field of every type and looks at what is shown. A field without a template would show the name of
/// its view model as text. A wrong binding does not throw, WPF writes it to the trace, so the test listens to the trace.
/// </summary>
[TestFixture]
public class FieldTemplatesSmokeTests
{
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
            var empty = Descendants<TextBlock>(window)
                .Where(block => HidesIfEmpty(block) && block.Text.Length == 0)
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

    [Test]
    public void EveryInputThatTheKeyboardReaches_HasANameForScreenReaders()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            Assert.That(NamelessInputs(window), Is.Empty);
            window.Close();
        });
    }

    [Test]
    public void APartOfATime_IsNamedWithTheLabelOfTheFieldAndThePart()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, _, _) = Open();

            string[] names = Descendants<NumberPart>(window)
                .SelectMany(part => Descendants<NumberBox>(part))
                .Select(SpokenName)
                .ToArray();

            Assert.That(names, Does.Contain("Time, Hours").And.Contain("Time, Minutes").And.Contain("Duration, Days"));
            window.Close();
        });
    }
}
