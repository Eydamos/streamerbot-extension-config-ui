using System.Collections.Generic;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.ViewModels.Fields;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Fields;

/// <summary>The behavior that every field has. A text field is the simplest one, so these tests use it.</summary>
[TestFixture]
public class FieldViewModelTests
{
    private static TextFieldViewModel Required(string? value = "hello")
    {
        var field = new TextFieldViewModel(TextOf(true), English);
        field.Load(value);
        return field;
    }

    [Test]
    public void Constructor_TakesLabelAndHelpInTheLanguageOfTheUser()
    {
        var field = new TextFieldViewModel(TextOf(true), German);

        Assert.That(field.Key, Is.EqualTo("text"));
        Assert.That(field.Label, Is.EqualTo("text"));
        Assert.That(field.Required, Is.True);
        Assert.That(field.IsActive, Is.True);
    }

    [Test]
    public void Load_IsNotAChangeSinceOpen()
    {
        TextFieldViewModel field = Required("hello");

        Assert.That(field.HasChangesSinceOpen, Is.False);
        Assert.That(field.OpenValue, Is.EqualTo("hello"));
    }

    [Test]
    public void HasChangesSinceOpen_ChangingAndChangingBackIsNoChange()
    {
        TextFieldViewModel field = Required("hello");

        field.Value = "other";
        Assert.That(field.HasChangesSinceOpen, Is.True);
        field.Value = "hello";

        Assert.That(field.HasChangesSinceOpen, Is.False);
    }

    [Test]
    public void HasChangesSinceOpen_IgnoresSpacesAtTheStartAndTheEnd()
    {
        TextFieldViewModel field = Required("hello");

        field.Value = "  hello ";

        Assert.That(field.HasChangesSinceOpen, Is.False);
    }

    [Test]
    public void DiffersFromStored_WithoutAStoredValueEveryFieldDiffers()
    {
        TextFieldViewModel field = Required("hello");

        Assert.That(field.DiffersFromStored, Is.True);
    }

    [Test]
    public void DiffersFromStored_ComparesWithTheStoredValue()
    {
        TextFieldViewModel field = Required("hello");
        field.SetBaseline(new StoredBaseline("hello", false, false));

        Assert.That(field.DiffersFromStored, Is.False);
        field.Value = "other";
        Assert.That(field.DiffersFromStored, Is.True);
        field.Value = "hello";
        Assert.That(field.DiffersFromStored, Is.False);
    }

    [Test]
    public void DiffersFromStored_ADefaultThatReplacedAnInvalidStoredValueDiffers()
    {
        TextFieldViewModel field = Required("hello");

        field.SetBaseline(new StoredBaseline("hello", true, false));

        Assert.That(field.DiffersFromStored, Is.True);
    }

    [Test]
    public void Marks_AreOnlySetIfThereAreStoredValues()
    {
        TextFieldViewModel withStored = Required("hello");
        withStored.SetBaseline(new StoredBaseline("old", false, true));
        TextFieldViewModel withoutStored = Required("hello");
        withoutStored.SetBaseline(null);

        Assert.That(withStored.HasChanged, Is.True);
        Assert.That(withStored.HasNew, Is.True);
        Assert.That(withoutStored.HasChanged, Is.False);
        Assert.That(withoutStored.HasNew, Is.False);
        Assert.That(withoutStored.HasNew, Is.False);
    }

    [Test]
    public void Error_ShowsOnlyAfterTheFieldWasTouched()
    {
        TextFieldViewModel field = Required(null);

        Assert.That(field.Error, Is.Null);
        Assert.That(field.HasError, Is.False);

        field.Touch();

        Assert.That(field.Error!.Code, Is.EqualTo(InputErrorCode.Required));
        Assert.That(field.ErrorText, Is.EqualTo("This field is required."));
        Assert.That(field.HasError, Is.True);
        Assert.That(field.IsTouched, Is.True);
    }

    [Test]
    public void Error_GoesAwayWhenTheInputIsFixed()
    {
        TextFieldViewModel field = Required(null);
        field.Touch();

        field.Value = "now valid";

        Assert.That(field.Error, Is.Null);
        Assert.That(field.ErrorText, Is.Null);
        Assert.That(field.HasError, Is.False);
    }

    [Test]
    public void ErrorText_IsInTheLanguageOfTheUser()
    {
        var field = new TextFieldViewModel(TextOf(true), German);
        field.Load(null);

        field.Touch();

        Assert.That(field.ErrorText, Is.EqualTo("Dieses Feld ist erforderlich."));
    }

    [Test]
    public void Validate_TouchesTheFieldAndReturnsTheError()
    {
        TextFieldViewModel field = Required(null);

        InputError? error = field.Validate();

        Assert.That(error!.Code, Is.EqualTo(InputErrorCode.Required));
        Assert.That(field.IsTouched, Is.True);
        Assert.That(Required("x").Validate(), Is.Null);
    }

    [Test]
    public void IsActive_AnInactiveFieldShowsNoErrorAndKeepsItsValue()
    {
        TextFieldViewModel field = Required(null);
        field.Touch();

        field.IsActive = false;

        Assert.That(field.Error, Is.Null);
        Assert.That(field.Validate(), Is.Null);
        field.IsActive = true;
        Assert.That(field.Error, Is.Not.Null);
    }

    [Test]
    public void TryGetValue_GivesTheTrimmedValueOrNull()
    {
        TextFieldViewModel field = Required("  x  ");

        Assert.That(field.TryGetValue(out object? value), Is.True);
        Assert.That(value, Is.EqualTo("x"));
        field.Value = "   ";
        Assert.That(field.TryGetValue(out value), Is.True);
        Assert.That(value, Is.Null);
    }

    [Test]
    public void Changes_ReportTheProperties()
    {
        TextFieldViewModel field = Required("hello");
        List<string> changes = RecordChanges(field);

        field.Value = "other";

        Assert.That(changes, Does.Contain("Value").And.Contain("HasChangesSinceOpen").And.Contain("DiffersFromStored"));
        Assert.That(changes, Does.Contain("Error").And.Contain("ErrorText"));
    }

    [Test]
    public void Value_NullBecomesAnEmptyText()
    {
        TextFieldViewModel field = Required("hello");

        field.Value = null!;

        Assert.That(field.Value, Is.Empty);
    }

    [Test]
    public void ATextOfOneLine_HasOneLine()
    {
        TextFieldViewModel field = Required();

        Assert.That(field.IsMultiline, Is.False);
        Assert.That(field.MinLines, Is.EqualTo(1));
        Assert.That(field.MaxLines, Is.EqualTo(1));
    }

    [Test]
    public void AMultilineTextWithOneLine_IsATextOfOneLine()
    {
        var node = new TextFieldNode(
            "t",
            ExtensionConfigUi.Tests.Model.ModelTestData.Localized("t"),
            null,
            true,
            null,
            1
        );

        var field = new TextFieldViewModel(node, English);

        Assert.That(field.IsMultiline, Is.False);
        Assert.That(field.MinLines, Is.EqualTo(1));
        Assert.That(field.MaxLines, Is.EqualTo(1));
    }

    [TestCase(2, 10)]
    [TestCase(4, 10)]
    [TestCase(8, 16)]
    public void AMultilineText_StartsWithItsLinesAndGrowsToTwiceThatButAtLeastTen(int lines, int expectedMax)
    {
        var node = new TextFieldNode(
            "t",
            ExtensionConfigUi.Tests.Model.ModelTestData.Localized("t"),
            null,
            true,
            null,
            lines
        );

        var field = new TextFieldViewModel(node, English);

        Assert.That(field.IsMultiline, Is.True);
        Assert.That(field.MinLines, Is.EqualTo(lines));
        Assert.That(field.MaxLines, Is.EqualTo(expectedMax));
    }

    [Test]
    public void Clear_EmptiesAnOptionalTextButNotARequiredOne()
    {
        TextFieldViewModel required = Required("x");
        var optional = new TextFieldViewModel(TextOf(false), English);
        optional.Load("y");

        required.ClearCommand.Execute(null);
        optional.ClearCommand.Execute(null);

        Assert.That(required.Value, Is.EqualTo("x"));
        Assert.That(required.CanClear, Is.False, "a required field has no button");
        Assert.That(optional.Value, Is.Empty);
        Assert.That(optional.CanClear, Is.True);
        Assert.That(required.ClearCommand, Is.SameAs(required.ClearCommand));
        Assert.That(required.ClearText, Is.EqualTo("Clear"));
    }

    [Test]
    public void MultilineLines_ComesFromTheModel()
    {
        Assert.That(Required().MultilineLines, Is.Null);
    }
}
