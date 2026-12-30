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
    private static IEnumerable<TestCaseData> EmptyValues()
    {
        yield return new TestCaseData(TextOf(true), TextOf(false), null);
        yield return new TestCaseData(TextOf(true), TextOf(false), "");
        yield return new TestCaseData(TextOf(true), TextOf(false), "   ");
        yield return new TestCaseData(Integer(true), Integer(false), null);
        yield return new TestCaseData(Decimal(true), Decimal(false), null);
        yield return new TestCaseData(Choice(true, "a"), Choice(false, "a"), null);
        yield return new TestCaseData(Choice(true, "a"), Choice(false, "a"), "");
        yield return new TestCaseData(
            MultiChoice(true, 2, null, "a", "b"),
            MultiChoice(false, 2, null, "a", "b"),
            null
        );
        yield return new TestCaseData(
            MultiChoice(true, 2, null, "a", "b"),
            MultiChoice(false, 2, null, "a", "b"),
            Strs()
        );
        yield return new TestCaseData(Time(true), Time(false), null);
        yield return new TestCaseData(Date(true), Date(false), null);
        yield return new TestCaseData(DateTimeField(true), DateTimeField(false), null);
        yield return new TestCaseData(Duration(true), Duration(false), null);
    }

    [TestCaseSource(nameof(EmptyValues))]
    public void Check_AnEmptyValueIsAnErrorOnlyForARequiredField(object required, object optional, object? value)
    {
        Assert.That(CodeOf(InputRules.Check((FieldNode)required, value)), Is.EqualTo(InputErrorCode.Required));
        Assert.That(InputRules.Check((FieldNode)optional, value), Is.Null);
    }

    [Test]
    public void Check_Text_HasNoRuleBesidesRequired()
    {
        Assert.That(InputRules.Check(TextOf(true), "x"), Is.Null);
    }

    [Test]
    public void Check_Integer_ChecksRangeAndStep()
    {
        IntegerFieldNode field = Integer(true, 0, 100, 10);

        Assert.That(InputRules.Check(field, 50L), Is.Null);
        Assert.That(CodeOf(InputRules.Check(field, 101L)), Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(CodeOf(InputRules.Check(field, 55L)), Is.EqualTo(InputErrorCode.NotOnStep));
    }

    [Test]
    public void Check_Integer_TakesTheLimitsAtTheEdgeOfLong()
    {
        IntegerFieldNode field = Integer(true, long.MinValue, long.MaxValue);

        Assert.That(InputRules.Check(field, long.MaxValue), Is.Null);
        Assert.That(InputRules.Check(field, long.MinValue), Is.Null);
    }

    [Test]
    public void Check_Decimal_ChecksRangeAndStep()
    {
        DecimalFieldNode field = Decimal(true, 0m, 1m, 0.25m);

        Assert.That(InputRules.Check(field, 0.75m), Is.Null);
        Assert.That(CodeOf(InputRules.Check(field, 1.25m)), Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(CodeOf(InputRules.Check(field, 0.3m)), Is.EqualTo(InputErrorCode.NotOnStep));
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
    public void Check_Time_ChecksTheRangeAndKeepsSecondsOfTheStoredValue()
    {
        TimeFieldNode field = Time(true, TimeSpan.FromHours(8), TimeSpan.FromHours(20));

        Assert.That(InputRules.Check(field, TimeSpan.FromHours(9)), Is.Null);
        Assert.That(InputRules.Check(field, TimeSpan.FromHours(9) + TimeSpan.FromSeconds(30)), Is.Null);
        Assert.That(CodeOf(InputRules.Check(field, TimeSpan.FromHours(7))), Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(CodeOf(InputRules.Check(field, TimeSpan.FromHours(21))), Is.EqualTo(InputErrorCode.OutOfRange));
    }

    [Test]
    public void Check_Date_ComparesTheDayAndIgnoresTheTimeOfDay()
    {
        DateFieldNode field = Date(true, new DateTime(2026, 5, 1), new DateTime(2026, 5, 31));

        Assert.That(InputRules.Check(field, new DateTime(2026, 5, 31, 23, 59, 0)), Is.Null);
        Assert.That(InputRules.Check(field, new DateTime(2026, 5, 1, 0, 0, 0)), Is.Null);
        Assert.That(CodeOf(InputRules.Check(field, new DateTime(2026, 6, 1))), Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(
            CodeOf(InputRules.Check(field, new DateTime(2026, 4, 30, 23, 0, 0))),
            Is.EqualTo(InputErrorCode.OutOfRange)
        );
    }

    [Test]
    public void Check_Date_AMinimumWithATimeOfDayDoesNotRejectTheSameDay()
    {
        DateFieldNode field = Date(true, new DateTime(2026, 5, 1, 12, 0, 0), null);

        Assert.That(InputRules.Check(field, new DateTime(2026, 5, 1)), Is.Null);
    }

    [Test]
    public void Check_DateTime_ChecksTheWholeValue()
    {
        DateTimeFieldNode field = DateTimeField(true, new DateTime(2026, 5, 1, 12, 0, 0), null);

        Assert.That(InputRules.Check(field, new DateTime(2026, 5, 1, 12, 0, 0)), Is.Null);
        Assert.That(
            CodeOf(InputRules.Check(field, new DateTime(2026, 5, 1, 11, 59, 0))),
            Is.EqualTo(InputErrorCode.BelowMin)
        );
    }

    [Test]
    public void Check_Duration_ChecksTheRange()
    {
        DurationFieldNode field = Duration(true, TimeSpan.FromMinutes(1), TimeSpan.FromHours(2));

        Assert.That(InputRules.Check(field, TimeSpan.FromMinutes(90)), Is.Null);
        Assert.That(CodeOf(InputRules.Check(field, TimeSpan.FromSeconds(30))), Is.EqualTo(InputErrorCode.OutOfRange));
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
