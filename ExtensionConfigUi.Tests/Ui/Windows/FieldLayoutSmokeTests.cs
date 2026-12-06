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

/// <summary>Opens the window with one field of every type and looks at the size and the place of the inputs.</summary>
[TestFixture]
public class FieldLayoutSmokeTests
{
    private static readonly string[] _inputKinds = { "NumberBox", "ComboBox", "DropDownBox", "TextBox" };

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
}
