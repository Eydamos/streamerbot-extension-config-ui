using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;

namespace ExtensionConfigUi.Tests.Validation.Input.Rules;

[TestFixture]
public class TemporalInputRulesTests
{
    private static TimeSpan Hours(double hours) => TimeSpan.FromHours(hours);

    [Test]
    public void CheckTime_ChecksTheRangeAndKeepsSecondsOfTheStoredValue()
    {
        TimeFieldNode field = Time(true, Hours(8), Hours(20));

        Assert.That(TemporalInputRules.CheckTime(field, Hours(9)), Is.Null);
        Assert.That(TemporalInputRules.CheckTime(field, Hours(9) + TimeSpan.FromSeconds(30)), Is.Null);
        Assert.That(CodeOf(TemporalInputRules.CheckTime(field, Hours(7))), Is.EqualTo(InputErrorCode.OutOfRange));
        Assert.That(CodeOf(TemporalInputRules.CheckTime(field, Hours(21))), Is.EqualTo(InputErrorCode.OutOfRange));
    }

    [Test]
    public void CheckTime_NeedsAValueIfRequired()
    {
        Assert.That(CodeOf(TemporalInputRules.CheckTime(Time(true), null)), Is.EqualTo(InputErrorCode.Required));
        Assert.That(TemporalInputRules.CheckTime(Time(false), null), Is.Null);
    }

    [Test]
    public void CheckDate_ComparesTheDayAndIgnoresTheTimeOfDay()
    {
        DateFieldNode field = Date(true, new DateTime(2026, 5, 1), new DateTime(2026, 5, 31));

        Assert.That(TemporalInputRules.CheckDate(field, new DateTime(2026, 5, 31, 23, 59, 0)), Is.Null);
        Assert.That(TemporalInputRules.CheckDate(field, new DateTime(2026, 5, 1, 0, 0, 0)), Is.Null);
        Assert.That(
            CodeOf(TemporalInputRules.CheckDate(field, new DateTime(2026, 6, 1))),
            Is.EqualTo(InputErrorCode.OutOfRange)
        );
        Assert.That(
            CodeOf(TemporalInputRules.CheckDate(field, new DateTime(2026, 4, 30, 23, 0, 0))),
            Is.EqualTo(InputErrorCode.OutOfRange)
        );
    }

    [Test]
    public void CheckDate_AMinimumWithATimeOfDayDoesNotRejectTheSameDay()
    {
        DateFieldNode field = Date(true, new DateTime(2026, 5, 1, 12, 0, 0), null);

        Assert.That(TemporalInputRules.CheckDate(field, new DateTime(2026, 5, 1)), Is.Null);
    }

    [Test]
    public void CheckDate_NeedsAValueIfRequired()
    {
        Assert.That(CodeOf(TemporalInputRules.CheckDate(Date(true), null)), Is.EqualTo(InputErrorCode.Required));
        Assert.That(TemporalInputRules.CheckDate(Date(false), null), Is.Null);
    }

    [Test]
    public void CheckDateTime_ChecksTheWholeValue()
    {
        DateTimeFieldNode field = DateTimeField(true, new DateTime(2026, 5, 1, 12, 0, 0), null);

        Assert.That(TemporalInputRules.CheckDateTime(field, new DateTime(2026, 5, 1, 12, 0, 0)), Is.Null);
        Assert.That(
            CodeOf(TemporalInputRules.CheckDateTime(field, new DateTime(2026, 5, 1, 11, 59, 0))),
            Is.EqualTo(InputErrorCode.BelowMin)
        );
        Assert.That(CodeOf(TemporalInputRules.CheckDateTime(field, null)), Is.EqualTo(InputErrorCode.Required));
    }

    [Test]
    public void CheckDuration_ChecksTheRange()
    {
        DurationFieldNode field = Duration(true, TimeSpan.FromMinutes(1), TimeSpan.FromHours(2));

        Assert.That(TemporalInputRules.CheckDuration(field, TimeSpan.FromMinutes(90)), Is.Null);
        Assert.That(
            CodeOf(TemporalInputRules.CheckDuration(field, TimeSpan.FromSeconds(30))),
            Is.EqualTo(InputErrorCode.OutOfRange)
        );
        Assert.That(CodeOf(TemporalInputRules.CheckDuration(field, null)), Is.EqualTo(InputErrorCode.Required));
        Assert.That(TemporalInputRules.CheckDuration(Duration(false), null), Is.Null);
    }

    [TestCase(0L, true)]
    [TestCase(59L, true)]
    [TestCase(60L, false)]
    [TestCase(-1L, false)]
    public void CheckPart_LimitsMinutesAndSecondsTo0Through59(long value, bool valid)
    {
        InputError? error = TemporalInputRules.CheckPart("minutes", value, TemporalInputRules.MaxMinutesOrSeconds);

        Assert.That(error is null, Is.EqualTo(valid));
        if (error is not null)
        {
            Assert.That(error.Code, Is.EqualTo(InputErrorCode.OutOfRange));
            Assert.That(error.Args, Is.EqualTo(new object[] { 0L, 59L }));
        }
    }

    [Test]
    public void CheckPart_HasNoUpperLimitIfThereIsNoMaximum()
    {
        Assert.That(TemporalInputRules.CheckPart("hours", 480, null), Is.Null);
        Assert.That(CodeOf(TemporalInputRules.CheckPart("hours", -1, null)), Is.EqualTo(InputErrorCode.BelowMin));
    }

    [Test]
    public void MaxHoursOf_Is23WithDaysAndUnlimitedWithout()
    {
        Assert.That(TemporalInputRules.MaxHoursOf(Duration(true, null, null, true)), Is.EqualTo(23L));
        Assert.That(TemporalInputRules.MaxHoursOf(Duration(true, null, null, false)), Is.Null);
    }
}
