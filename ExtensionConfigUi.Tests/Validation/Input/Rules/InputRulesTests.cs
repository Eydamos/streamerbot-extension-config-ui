using System;
using System.Collections.Generic;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;

namespace ExtensionConfigUi.Tests.Validation.Input.Rules;

[TestFixture]
public class InputRulesTests
{
    [TestCase(null, true)]
    [TestCase("", true)]
    [TestCase("   ", true)]
    [TestCase("x", false)]
    public void Check_Text_RequiredMeansNotEmptyAfterTrimming(string? value, bool isRequiredError)
    {
        InputError? error = InputRules.Check(TextOf(true), value);

        Assert.That(CodeOf(error), Is.EqualTo(isRequiredError ? InputErrorCode.Required : null));
    }

    [Test]
    public void Check_Text_OptionalMayBeEmpty()
    {
        Assert.That(InputRules.Check(TextOf(false), null), Is.Null);
        Assert.That(InputRules.Check(TextOf(false), "  "), Is.Null);
    }

    [Test]
    public void Check_Integer_ChecksRequiredRangeAndStep()
    {
        IntegerFieldNode field = Integer(true, 0, 100, 10);

        Assert.That(CodeOf(InputRules.Check(field, null)), Is.EqualTo(InputErrorCode.Required));
        Assert.That(InputRules.Check(field, 50L), Is.Null);
        Assert.That(CodeOf(InputRules.Check(field, 101L)), Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(CodeOf(InputRules.Check(field, 55L)), Is.EqualTo(InputErrorCode.NotOnStep));
        Assert.That(InputRules.Check(Integer(false), null), Is.Null);
    }

    [Test]
    public void Check_Integer_TakesTheLimitsAtTheEdgeOfLong()
    {
        IntegerFieldNode field = Integer(true, long.MinValue, long.MaxValue);

        Assert.That(InputRules.Check(field, long.MaxValue), Is.Null);
        Assert.That(InputRules.Check(field, long.MinValue), Is.Null);
    }

    [Test]
    public void Check_Decimal_ChecksRequiredRangeAndStep()
    {
        DecimalFieldNode field = Decimal(true, 0m, 1m, 0.25m);

        Assert.That(CodeOf(InputRules.Check(field, null)), Is.EqualTo(InputErrorCode.Required));
        Assert.That(InputRules.Check(field, 0.75m), Is.Null);
        Assert.That(CodeOf(InputRules.Check(field, 1.25m)), Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(CodeOf(InputRules.Check(field, 0.3m)), Is.EqualTo(InputErrorCode.NotOnStep));
        Assert.That(InputRules.Check(Decimal(false), null), Is.Null);
    }

    [Test]
    public void Check_Bool_HasNoRule()
    {
        Assert.That(InputRules.Check(Bool("b"), true), Is.Null);
        Assert.That(InputRules.Check(Bool("b"), false), Is.Null);
    }

    [Test]
    public void Check_Choice_AndMultiChoice_UseTheChoiceRules()
    {
        Assert.That(CodeOf(InputRules.Check(Choice(true, "a"), "z")), Is.EqualTo(InputErrorCode.NotAnOption));
        Assert.That(
            CodeOf(InputRules.Check(MultiChoice(true, null, 1, "a", "b"), (IReadOnlyList<string>)Strs("a", "b"))),
            Is.EqualTo(InputErrorCode.TooManySelected)
        );
    }

    [Test]
    public void Check_TimeDateDateTimeDuration_UseTheTemporalRules()
    {
        Assert.That(
            CodeOf(InputRules.Check(Time(true, TimeSpan.FromHours(1)), TimeSpan.Zero)),
            Is.EqualTo(InputErrorCode.BelowMin)
        );
        Assert.That(
            CodeOf(InputRules.Check(Date(true, new DateTime(2026, 1, 2)), new DateTime(2026, 1, 1))),
            Is.EqualTo(InputErrorCode.BelowMin)
        );
        Assert.That(
            CodeOf(InputRules.Check(DateTimeField(true, null, new DateTime(2026, 1, 1)), new DateTime(2026, 1, 2))),
            Is.EqualTo(InputErrorCode.AboveMax)
        );
        Assert.That(
            CodeOf(InputRules.Check(Duration(true, null, TimeSpan.FromHours(1)), TimeSpan.FromHours(2))),
            Is.EqualTo(InputErrorCode.AboveMax)
        );
    }

    [Test]
    public void Check_PutsTheKeyOfTheFieldInTheError()
    {
        Assert.That(InputRules.Check(Integer(true, 1, 2), 5L)!.FieldKey, Is.EqualTo("integer"));
    }

    [Test]
    public void Check_RejectsNullAndUnknownFieldTypes()
    {
        Assert.Throws<ArgumentNullException>(() => InputRules.Check(null!, 1L));
        Assert.Throws<ArgumentException>(() => InputRules.Check(new UnknownField(), 1L));
    }

    private sealed class UnknownField : FieldNode
    {
        public UnknownField()
            : base("unknown", Localized("unknown"), null, true) { }
    }
}
