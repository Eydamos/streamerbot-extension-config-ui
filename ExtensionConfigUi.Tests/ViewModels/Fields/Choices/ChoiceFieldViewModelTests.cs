using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Fields.Choices;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Fields.Choices;

[TestFixture]
public class ChoiceFieldViewModelTests
{
    private static ChoiceFieldViewModel Choice(bool required, string? value)
    {
        var field = new ChoiceFieldViewModel(
            ExtensionConfigUi.Tests.Validation.Input.InputTestData.Choice(required, "a", "b"),
            English
        );
        field.Load(value);
        return field;
    }

    private static MultiChoiceFieldViewModel Multi(
        IReadOnlyList<string>? value,
        bool required = false,
        int? min = null,
        int? max = null,
        params string[] options
    )
    {
        string[] values = options.Length == 0 ? Strs("a", "b", "c") : options;
        var field = new MultiChoiceFieldViewModel(MultiChoice(required, min, max, values), English);
        field.Load(value);
        return field;
    }

    [Test]
    public void Choice_HasTheOptionsWithTheirLabels()
    {
        ChoiceFieldViewModel field = Choice(true, "a");

        Assert.That(field.Options.Select(option => option.Value), Is.EqualTo(Strs("a", "b")));
        Assert.That(field.Options[0].Label, Is.EqualTo("a"));
        Assert.That(field.SelectedValue, Is.EqualTo("a"));
    }

    [Test]
    public void Choice_ValueIsTheSelectedOption_AndClearEmptiesIt()
    {
        ChoiceFieldViewModel field = Choice(false, "a");

        field.SelectedValue = "b";
        Assert.That(field.TryGetValue(out object? value), Is.True);
        Assert.That(value, Is.EqualTo("b"));
        field.Clear();

        Assert.That(field.SelectedValue, Is.Null);
        Assert.That(field.HasChangesSinceOpen, Is.True);
    }

    [Test]
    public void Choice_ARequiredChoiceCannotBeEmpty()
    {
        Assert.That(Choice(true, null).Validate()!.Code, Is.EqualTo(InputErrorCode.Required));
        Assert.That(Choice(false, null).Validate(), Is.Null);
    }

    [Test]
    public void Multi_ReadsTheSelectedOptionsInTheOrderOfTheOptions()
    {
        MultiChoiceFieldViewModel field = Multi(Strs("c", "a"));

        field.TryGetValue(out object? value);

        Assert.That((IReadOnlyList<string>)value!, Is.EqualTo(Strs("a", "c")));
    }

    [Test]
    public void Multi_NothingSelectedIsAnEmptyValue()
    {
        MultiChoiceFieldViewModel field = Multi(null);

        field.TryGetValue(out object? value);

        Assert.That(value, Is.Null);
        Assert.That(field.Validate(), Is.Null);
    }

    [Test]
    public void Multi_AClickChangesTheValueAndTheSummary()
    {
        MultiChoiceFieldViewModel field = Multi(null);
        List<string> changes = RecordChanges(field);
        Assert.That(field.SummaryText, Is.EqualTo("Nothing selected"));

        field.Options[1].IsSelected = true;
        field.Options[2].IsSelected = true;

        Assert.That(field.SummaryText, Is.EqualTo("2 selected"));
        Assert.That(field.HasChangesSinceOpen, Is.True);
        Assert.That(changes, Does.Contain("SummaryText"));
        field.Options[1].IsSelected = false;
        field.Options[2].IsSelected = false;
        Assert.That(field.HasChangesSinceOpen, Is.False);
    }

    [Test]
    public void Multi_SummaryIsInTheLanguageOfTheUser()
    {
        var field = new MultiChoiceFieldViewModel(MultiChoice(false, null, null, "a", "b"), German);
        field.Load(Strs("a"));

        Assert.That(field.SummaryText, Is.EqualTo("1 ausgewählt"));
    }

    [Test]
    public void Multi_AtTheMaximumTheOtherOptionsCannotBeChosen()
    {
        MultiChoiceFieldViewModel field = Multi(null, max: 2);

        field.Options[0].IsSelected = true;
        field.Options[1].IsSelected = true;

        Assert.That(field.Options.Select(option => option.IsEnabled), Is.EqualTo(new List<bool> { true, true, false }));
        field.Options[0].IsSelected = false;
        Assert.That(field.Options.All(option => option.IsEnabled), Is.True);
    }

    [Test]
    public void Multi_ChecksTheMinimumAndTheMaximum()
    {
        Assert.That(Multi(Strs("a"), min: 2).Validate()!.Code, Is.EqualTo(InputErrorCode.TooFewSelected));
        Assert.That(Multi(Strs("a", "b", "c"), max: 2).Validate()!.Code, Is.EqualTo(InputErrorCode.TooManySelected));
        Assert.That(Multi(null, required: true).Validate()!.Code, Is.EqualTo(InputErrorCode.Required));
    }

    [Test]
    public void Multi_HasASearchBoxFromEightOptions()
    {
        string[] many = Strs("1", "2", "3", "4", "5", "6", "7", "8");

        Assert.That(Multi(null).HasSearch, Is.False);
        Assert.That(Multi(null, options: many).HasSearch, Is.True);
        Assert.That(Multi(null).AsList, Is.False);
    }

    [Test]
    public void Search_HidesTheOptionsThatDoNotContainTheTextAndKeepsTheChosenOnes()
    {
        MultiChoiceFieldViewModel field = Multi(Strs("b"), options: Strs("Apple", "Banana", "Cherry"));
        List<string> changes = RecordChanges(field.Options[0]);

        field.SearchText = "an";

        Assert.That(
            field.Options.Select(option => option.IsVisible),
            Is.EqualTo(new List<bool> { false, true, false })
        );
        Assert.That(changes, Does.Contain("IsVisible"));
        field.SearchText = "";
        Assert.That(field.Options.All(option => option.IsVisible), Is.True);
        Assert.That(field.SearchPlaceholder, Is.EqualTo("Search"));
    }

    [Test]
    public void Search_IgnoresTheCaseAndAnUnchangedText()
    {
        MultiChoiceFieldViewModel field = Multi(null, options: Strs("Apple", "Banana"));
        List<string> changes = RecordChanges(field);

        field.SearchText = "APPLE";
        field.SearchText = "APPLE";
        field.SearchText = null!;

        Assert.That(field.Options.All(option => option.IsVisible), Is.True);
        Assert.That(changes.Count(name => name == "SearchText"), Is.EqualTo(2));
    }

    [Test]
    public void Load_MultipleChoice_ChoosesTheOptionsInOneStep()
    {
        MultiChoiceFieldViewModel field = Multi(Strs("a", "b", "c"));
        int summaries = 0;
        field.PropertyChanged += (_, e) => summaries += e.PropertyName == nameof(field.SummaryText) ? 1 : 0;

        field.Load(new List<string> { "a", "b" });

        Assert.That(summaries, Is.EqualTo(1), "the summary changes once, not for each option");
        Assert.That(field.SummaryText, Does.Contain("2"));
    }

    [Test]
    public void Clear_UnchoosesAllOptionsOfAnOptionalMultipleChoice_AndEmptiesAChoice()
    {
        MultiChoiceFieldViewModel optional = Multi(Strs("a", "b"));
        MultiChoiceFieldViewModel required = Multi(Strs("a"), required: true);
        ChoiceFieldViewModel choice = Choice(false, "a");

        optional.ClearCommand.Execute(null);
        required.ClearCommand.Execute(null);
        choice.ClearCommand.Execute(null);

        Assert.That(optional.Options.Any(option => option.IsSelected), Is.False);
        Assert.That(optional.CanClear, Is.True);
        Assert.That(required.Options[0].IsSelected, Is.True, "a required field keeps its choice");
        Assert.That(required.CanClear, Is.False);
        Assert.That(choice.SelectedValue, Is.Null);
        Assert.That(choice.CanClear, Is.True);
    }

    [Test]
    public void Option_ReportsChanges()
    {
        var option = new OptionViewModel("a", "A");
        List<string> changes = RecordChanges(option);

        option.IsSelected = true;
        option.IsEnabled = false;

        Assert.That(changes, Is.EqualTo(new List<string> { "IsSelected", "IsEnabled" }));
        Assert.Throws<System.ArgumentNullException>(() => _ = new OptionViewModel(null!, "A"));
        Assert.Throws<System.ArgumentNullException>(() => _ = new OptionViewModel("a", null!));
    }
}
