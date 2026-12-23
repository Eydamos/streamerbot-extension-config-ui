using System.Collections.Generic;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Fields.Numbers;

[TestFixture]
public class NumberFieldViewModelTests
{
    private static NumberFieldViewModel Integer(
        object? value,
        UiLocalizer? localizer = null,
        bool required = true,
        long? min = 0,
        long? max = 100,
        long? step = null
    )
    {
        var field = NumberFieldViewModel.ForInteger(
            ExtensionConfigUi.Tests.Validation.Input.InputTestData.Integer(required, min, max, step),
            localizer ?? English
        );
        field.Load(value);
        return field;
    }

    private static NumberFieldViewModel Decimal(
        object? value,
        UiLocalizer? localizer = null,
        decimal? min = null,
        decimal? max = null,
        decimal? step = null
    )
    {
        var field = NumberFieldViewModel.ForDecimal(
            ExtensionConfigUi.Tests.Validation.Input.InputTestData.Decimal(true, min, max, step),
            localizer ?? English
        );
        field.Load(value);
        return field;
    }

    [Test]
    public void Load_ShowsTheValueInTheLanguageOfTheUser()
    {
        Assert.That(Integer(50L).InputText, Is.EqualTo("50"));
        Assert.That(Decimal(0.5m, English).InputText, Is.EqualTo("0.5"));
        Assert.That(Decimal(0.5m, German).InputText, Is.EqualTo("0,5"));
        Assert.That(Integer(null).InputText, Is.Empty);
    }

    [Test]
    public void Load_ShowsADecimalWithoutTrailingZeros()
    {
        Assert.That(Decimal(0.50m).InputText, Is.EqualTo("0.5"));
        Assert.That(Decimal(2.0m).InputText, Is.EqualTo("2"));
    }

    [Test]
    public void TryGetValue_WholeNumbersAreLongAndDecimalNumbersAreDecimal()
    {
        NumberFieldViewModel integer = Integer(12L);
        NumberFieldViewModel number = Decimal(1.5m);

        Assert.That(integer.TryGetValue(out object? whole), Is.True);
        Assert.That(whole, Is.EqualTo(12L).And.TypeOf<long>());
        Assert.That(number.TryGetValue(out object? fraction), Is.True);
        Assert.That(fraction, Is.EqualTo(1.5m).And.TypeOf<decimal>());
    }

    [Test]
    public void InputText_IsReadInTheLanguageOfTheUser()
    {
        NumberFieldViewModel german = Decimal(null, German);
        german.InputText = "0,75";

        Assert.That(german.Value, Is.EqualTo(0.75m));
        german.InputText = "0.75";
        Assert.That(german.Value, Is.Null);
    }

    [Test]
    public void InputText_ATextThatIsNoNumberIsNoValueAndShowsItsError()
    {
        NumberFieldViewModel field = Integer(5L);

        field.InputText = "abc";

        Assert.That(field.TryGetValue(out object? value), Is.False);
        Assert.That(value, Is.Null);
        Assert.That(field.Value, Is.Null);
        field.Touch();
        Assert.That(field.Error!.Code, Is.EqualTo(InputErrorCode.NotAWholeNumber));
        Assert.That(field.ErrorText, Is.EqualTo("Enter a whole number."));
    }

    [Test]
    public void InputText_ADecimalTextThatIsNoNumberSaysInvalidNumber()
    {
        NumberFieldViewModel field = Decimal(1m, German);

        field.InputText = "0.5";
        field.Touch();

        Assert.That(field.Error!.Code, Is.EqualTo(InputErrorCode.NotANumber));
        Assert.That(field.ErrorText, Is.EqualTo("Ungültige Zahl."));
    }

    [Test]
    public void HasChangesSinceOpen_AnInvalidTextIsAChangeAndBackToTheOldValueIsNone()
    {
        NumberFieldViewModel field = Integer(5L);

        field.InputText = "abc";
        Assert.That(field.HasChangesSinceOpen, Is.True);
        field.InputText = "5";

        Assert.That(field.HasChangesSinceOpen, Is.False);
    }

    [Test]
    public void HasChangesSinceOpen_ComparesTheNumberNotTheText()
    {
        NumberFieldViewModel field = Decimal(0.5m);

        field.InputText = "0.50";

        Assert.That(field.HasChangesSinceOpen, Is.False);
    }

    [Test]
    public void Touch_ShowsTheNumberTheWayItIsSaved()
    {
        NumberFieldViewModel field = Integer(null, German);
        field.InputText = "1.000";

        field.Touch();

        Assert.That(field.InputText, Is.EqualTo("1000"));
        Assert.That(field.TryGetValue(out object? value), Is.True);
        Assert.That(value, Is.EqualTo(1000L));
    }

    [Test]
    public void Touch_LeavesATextThatIsNoNumber()
    {
        NumberFieldViewModel field = Integer(null);
        field.InputText = "12x";

        field.Touch();

        Assert.That(field.InputText, Is.EqualTo("12x"));
    }

    [Test]
    public void Error_RangeAndStepAreChecked()
    {
        NumberFieldViewModel tooBig = Integer(500L);
        NumberFieldViewModel offStep = Integer(55L, step: 10);

        Assert.That(tooBig.Validate()!.Code, Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(tooBig.ErrorText, Is.EqualTo("Must be between 0 and 100."));
        Assert.That(offStep.Validate()!.Code, Is.EqualTo(InputErrorCode.NotOnStep));
    }

    [Test]
    public void Load_AValueThatBreaksARuleShowsItsErrorAtOnce_AnEmptyRequiredNumberDoesNot()
    {
        Assert.That(Integer(500L).Error, Is.Not.Null);
        Assert.That(Integer(null).Error, Is.Null);
        Assert.That(Integer(5L).Error, Is.Null);
    }

    [Test]
    public void Error_ARequiredNumberCannotBeEmpty_AnOptionalOneCan()
    {
        Assert.That(Integer(null).Validate()!.Code, Is.EqualTo(InputErrorCode.Required));
        Assert.That(Integer(null, required: false).Validate(), Is.Null);
    }

    [Test]
    public void Slider_NeedsAMinimumAndAMaximum()
    {
        Assert.That(Integer(1L).HasSlider, Is.True);
        Assert.That(Integer(1L, max: null).HasSlider, Is.False);
        Assert.That(Integer(1L, min: null).HasSlider, Is.False);
    }

    [Test]
    public void Slider_CanBeTurnedOffByTheAuthor()
    {
        var node = new IntegerFieldNode(
            "n",
            ExtensionConfigUi.Tests.Model.ModelTestData.Localized("n"),
            null,
            true,
            null,
            0,
            100,
            null,
            true
        );

        Assert.That(NumberFieldViewModel.ForInteger(node, English).HasSlider, Is.False);
    }

    [Test]
    public void SliderStep_UsesTheStepOfTheAuthorOrADefault()
    {
        Assert.That(Integer(1L).SliderStep, Is.EqualTo(1m));
        Assert.That(Integer(1L, step: 5).SliderStep, Is.EqualTo(5m));
        Assert.That(Decimal(1m).SliderStep, Is.EqualTo(0.05m));
        Assert.That(Decimal(1m, step: 0.5m).SliderStep, Is.EqualTo(0.5m));
        Assert.That(Integer(1L, step: 5).Step, Is.EqualTo(5m));
    }

    [Test]
    public void Value_SettingItWritesTheText_AndNullEmptiesIt()
    {
        NumberFieldViewModel field = Decimal(null, German);

        field.Value = 2.5m;
        Assert.That(field.InputText, Is.EqualTo("2,5"));
        field.Value = null;

        Assert.That(field.InputText, Is.Empty);
    }

    [Test]
    public void Clear_EmptiesTheInput()
    {
        NumberFieldViewModel field = Integer(5L, required: false);

        field.Clear();

        Assert.That(field.InputText, Is.Empty);
        Assert.That(field.TryGetValue(out object? value), Is.True);
        Assert.That(value, Is.Null);
    }

    [Test]
    public void SliderValue_AtZeroKeepsTheZero()
    {
        // The slider wrote null at the value 0 once, so the box was empty. The slider has a double and never null.
        NumberFieldViewModel field = Decimal(0.5m, English, 0m, 1m, 0.1m);

        field.SliderValue = 0;

        Assert.That(field.InputText, Is.EqualTo("0"));
        Assert.That(field.Value, Is.EqualTo(0m));
        Assert.That(field.TryGetValue(out object? value), Is.True);
        Assert.That(value, Is.EqualTo(0m));
    }

    [Test]
    public void SliderValue_FollowsTheInputAndIsTheMinimumForAnEmptyInput()
    {
        NumberFieldViewModel field = Integer(40L, min: 10, max: 90);
        List<string> changes = ExtensionConfigUi.Tests.ViewModels.ViewModelTestData.RecordChanges(field);

        Assert.That(field.SliderValue, Is.EqualTo(40d));
        Assert.That(field.SliderMinimum, Is.EqualTo(10d));
        Assert.That(field.SliderMaximum, Is.EqualTo(90d));
        field.InputText = "55";
        Assert.That(changes, Does.Contain("SliderValue"));
        Assert.That(field.SliderValue, Is.EqualTo(55d));
        field.InputText = "";

        Assert.That(field.SliderValue, Is.EqualTo(10d));
    }

    [Test]
    public void SliderValue_WithoutLimitsUsesZeroToOne()
    {
        NumberFieldViewModel field = Integer(null, min: null, max: null);

        Assert.That(field.SliderMinimum, Is.EqualTo(0d));
        Assert.That(field.SliderMaximum, Is.EqualTo(1d));
        Assert.That(field.SliderValue, Is.EqualTo(0d));
    }

    [Test]
    public void ClearCommand_EmptiesTheInput()
    {
        NumberFieldViewModel field = Integer(5L, required: false);

        field.ClearCommand.Execute(null);

        Assert.That(field.InputText, Is.Empty);
        Assert.That(field.CanClear, Is.True);
        Assert.That(Integer(5L).CanClear, Is.False);
    }

    [Test]
    public void MinAndMax_AreTheLimitsOfTheField()
    {
        NumberFieldViewModel field = Integer(1L, min: 2, max: 9);

        Assert.That(field.Min, Is.EqualTo(2m));
        Assert.That(field.Max, Is.EqualTo(9m));
    }
}
