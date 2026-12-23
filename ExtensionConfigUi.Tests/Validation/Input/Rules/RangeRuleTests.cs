using System;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Validation.Input.Rules;

[TestFixture]
public class RangeRuleTests
{
    [Test]
    public void Check_AcceptsValuesOnTheLimits()
    {
        Assert.That(RangeRule.Check("k", 5, 5, 10), Is.Null);
        Assert.That(RangeRule.Check("k", 10, 5, 10), Is.Null);
        Assert.That(RangeRule.Check("k", 7, 5, 10), Is.Null);
    }

    [Test]
    public void Check_AcceptsAnyValueWithoutLimits()
    {
        Assert.That(RangeRule.Check<int>("k", int.MinValue, null, null), Is.Null);
        Assert.That(RangeRule.Check<int>("k", int.MaxValue, null, null), Is.Null);
    }

    [Test]
    public void Check_NamesBothLimitsIfTheFieldHasBoth()
    {
        InputError? below = RangeRule.Check("k", 4, 5, 10);
        InputError? above = RangeRule.Check("k", 11, 5, 10);

        Assert.That(below!.Code, Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(below.Args, Is.EqualTo(new object[] { 5, 10 }));
        Assert.That(above!.Code, Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(below.FieldKey, Is.EqualTo("k"));
    }

    [Test]
    public void Check_NamesTheMinimumIfThereIsNoMaximum()
    {
        InputError? error = RangeRule.Check("k", 4, 5, null);

        Assert.That(error!.Code, Is.EqualTo(InputErrorCode.BelowMin));
        Assert.That(error.Args, Is.EqualTo(new object[] { 5 }));
    }

    [Test]
    public void Check_NamesTheMaximumIfThereIsNoMinimum()
    {
        InputError? error = RangeRule.Check("k", 11, null, 10);

        Assert.That(error!.Code, Is.EqualTo(InputErrorCode.AboveMax));
        Assert.That(error.Args, Is.EqualTo(new object[] { 10 }));
    }

    [Test]
    public void Check_WorksForDatesAndTimes()
    {
        Assert.That(
            RangeRule.Check("k", new DateTime(2026, 1, 2), new DateTime(2026, 1, 3), null)!.Code,
            Is.EqualTo(InputErrorCode.BelowMin)
        );
        Assert.That(
            RangeRule.Check("k", TimeSpan.FromHours(5), null, TimeSpan.FromHours(4))!.Code,
            Is.EqualTo(InputErrorCode.AboveMax)
        );
    }
}
