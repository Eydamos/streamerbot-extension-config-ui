using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;

namespace ExtensionConfigUi.Tests.Validation.Input.Rules;

[TestFixture]
public class TimePartRulesTests
{
    [TestCase(0L, true)]
    [TestCase(59L, true)]
    [TestCase(60L, false)]
    [TestCase(-1L, false)]
    public void Check_LimitsMinutesAndSecondsTo0Through59(long value, bool valid)
    {
        InputError? error = TimePartRules.Check("minutes", value, TimePartRules.MaxMinutesOrSeconds);

        Assert.That(error is null, Is.EqualTo(valid));
        if (error is not null)
        {
            Assert.That(error.Code, Is.EqualTo(InputErrorCode.OutOfRange));
            Assert.That(error.Args, Is.EqualTo(new object[] { 0L, 59L }));
        }
    }

    [Test]
    public void Check_HasNoUpperLimitIfThereIsNoMaximum()
    {
        Assert.That(TimePartRules.Check("hours", 480, null), Is.Null);
        Assert.That(CodeOf(TimePartRules.Check("hours", -1, null)), Is.EqualTo(InputErrorCode.BelowMin));
    }

    [Test]
    public void MaxHoursOf_Is23WithDaysAndUnlimitedWithout()
    {
        Assert.That(TimePartRules.MaxHoursOf(Duration(true, null, null, true)), Is.EqualTo(23L));
        Assert.That(TimePartRules.MaxHoursOf(Duration(true, null, null, false)), Is.Null);
    }
}
