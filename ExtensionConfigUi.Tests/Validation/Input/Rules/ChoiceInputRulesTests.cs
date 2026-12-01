using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;

namespace ExtensionConfigUi.Tests.Validation.Input.Rules;

[TestFixture]
public class ChoiceInputRulesTests
{
    [Test]
    public void CheckChoice_AcceptsAnOptionAndRejectsOtherValues()
    {
        ChoiceFieldNode field = Choice(true, "a", "b");

        Assert.That(ChoiceInputRules.CheckChoice(field, "a"), Is.Null);
        Assert.That(CodeOf(ChoiceInputRules.CheckChoice(field, "c")), Is.EqualTo(InputErrorCode.NotAnOption));
    }

    [TestCase(null)]
    [TestCase("")]
    public void CheckChoice_NeedsAnAnswerIfTheFieldIsRequired(string? value)
    {
        Assert.That(
            CodeOf(ChoiceInputRules.CheckChoice(Choice(true, "a"), value)),
            Is.EqualTo(InputErrorCode.Required)
        );
        Assert.That(ChoiceInputRules.CheckChoice(Choice(false, "a"), value), Is.Null);
    }

    [Test]
    public void CheckMultiChoice_AcceptsOptionsInAnyCount()
    {
        MultiChoiceFieldNode field = MultiChoice(false, null, null, "a", "b", "c");

        Assert.That(ChoiceInputRules.CheckMultiChoice(field, Strs("a", "c")), Is.Null);
    }

    [Test]
    public void CheckMultiChoice_RejectsAValueThatIsNoOption()
    {
        MultiChoiceFieldNode field = MultiChoice(false, null, null, "a", "b");

        Assert.That(
            CodeOf(ChoiceInputRules.CheckMultiChoice(field, Strs("a", "x"))),
            Is.EqualTo(InputErrorCode.NotAnOption)
        );
    }

    [Test]
    public void CheckMultiChoice_RequiredNeedsOneChoiceAndSaysRequired()
    {
        MultiChoiceFieldNode field = MultiChoice(true, 2, null, "a", "b", "c");

        Assert.That(CodeOf(ChoiceInputRules.CheckMultiChoice(field, Strs())), Is.EqualTo(InputErrorCode.Required));
        Assert.That(CodeOf(ChoiceInputRules.CheckMultiChoice(field, null)), Is.EqualTo(InputErrorCode.Required));
    }

    [Test]
    public void CheckMultiChoice_OptionalMayStayEmptyEvenWithAMinimum()
    {
        MultiChoiceFieldNode field = MultiChoice(false, 2, null, "a", "b", "c");

        Assert.That(ChoiceInputRules.CheckMultiChoice(field, Strs()), Is.Null);
    }

    [Test]
    public void CheckMultiChoice_ChecksTheMinimumAndTheMaximum()
    {
        MultiChoiceFieldNode field = MultiChoice(false, 2, 3, "a", "b", "c", "d");

        InputError? few = ChoiceInputRules.CheckMultiChoice(field, Strs("a"));
        InputError? many = ChoiceInputRules.CheckMultiChoice(field, Strs("a", "b", "c", "d"));

        Assert.That(few!.Code, Is.EqualTo(InputErrorCode.TooFewSelected));
        Assert.That(few.Args, Is.EqualTo(new object[] { 2 }));
        Assert.That(many!.Code, Is.EqualTo(InputErrorCode.TooManySelected));
        Assert.That(many.Args, Is.EqualTo(new object[] { 3 }));
        Assert.That(ChoiceInputRules.CheckMultiChoice(field, Strs("a", "b")), Is.Null);
        Assert.That(ChoiceInputRules.CheckMultiChoice(field, Strs("a", "b", "c")), Is.Null);
    }
}
