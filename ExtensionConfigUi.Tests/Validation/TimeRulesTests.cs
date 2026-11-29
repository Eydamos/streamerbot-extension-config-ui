using System;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.ValidatorTestHelper;

namespace ExtensionConfigUi.Tests.Validation;

/// <summary>The rules for times, dates, dates with a time and durations.</summary>
[TestFixture]
public class TimeRulesTests
{
    private static readonly TimeSpan _almostADay = new(23, 59, 0);

    // --- Time of day -------------------------------------------------------------------------------------------

    [Test]
    public void TimeOutOfDay_MidnightAnd2359_AreFine()
    {
        AssertNone(Validate(Time("t", TimeSpan.Zero, TimeSpan.Zero, _almostADay)));
        AssertNone(Validate(Time("t", _almostADay)));
    }

    [Test]
    public void TimeOutOfDay_24HoursOrMore_IsReported()
    {
        AssertOnly(Validate(Time("t", TimeSpan.FromHours(24))), ProblemCode.TimeOutOfDay, "t");
        AssertOnly(Validate(Time("t", TimeSpan.FromHours(25))), ProblemCode.TimeOutOfDay, "t");
    }

    [Test]
    public void TimeOutOfDay_Negative_IsReported()
    {
        AssertOnly(Validate(Time("t", TimeSpan.FromMinutes(-1))), ProblemCode.TimeOutOfDay, "t");
    }

    [Test]
    public void TimeOutOfDay_IsCheckedForMinAndMax_Too()
    {
        AssertOnly(Validate(Time("t", min: TimeSpan.FromHours(-1))), ProblemCode.TimeOutOfDay, "t");
        AssertOnly(Validate(Time("t", max: TimeSpan.FromHours(24))), ProblemCode.TimeOutOfDay, "t");
    }

    [Test]
    public void TimeNotMinutePrecise_SecondsOrFractions_AreReported_ForDefaultMinAndMax()
    {
        AssertOnly(Validate(Time("t", new TimeSpan(10, 30, 15))), ProblemCode.TimeNotMinutePrecise, "t");
        AssertOnly(Validate(Time("t", min: new TimeSpan(10, 30, 15))), ProblemCode.TimeNotMinutePrecise, "t");
        AssertOnly(
            Validate(Time("t", max: new TimeSpan(10, 30, 0).Add(TimeSpan.FromMilliseconds(1)))),
            ProblemCode.TimeNotMinutePrecise,
            "t"
        );
    }

    [Test]
    public void TimeNotMinutePrecise_WholeMinutes_AreFine()
    {
        AssertNone(Validate(Time("t", new TimeSpan(10, 30, 0))));
    }

    [Test]
    public void TimeRange_MinGreaterThanMax_AndDefaultOutsideOfIt_AreReported()
    {
        AssertOnly(
            Validate(Time("t", min: TimeSpan.FromHours(10), max: TimeSpan.FromHours(9))),
            ProblemCode.RangeInvalid,
            "t"
        );
        AssertOnly(
            Validate(Time("t", TimeSpan.FromHours(8), TimeSpan.FromHours(9), TimeSpan.FromHours(10))),
            ProblemCode.DefaultOutOfRange,
            "t"
        );
        AssertNone(Validate(Time("t", TimeSpan.FromHours(9), TimeSpan.FromHours(9), TimeSpan.FromHours(9))));
    }

    // --- Date --------------------------------------------------------------------------------------------------

    [Test]
    public void DateRange_MinGreaterThanMax_IsReported()
    {
        AssertOnly(
            Validate(Date("d", min: new DateTime(2026, 12, 25), max: new DateTime(2026, 12, 24))),
            ProblemCode.RangeInvalid,
            "d"
        );
    }

    [Test]
    public void DateRange_DefaultOutsideTheRange_IsReported_AndOnTheBoundsIsFine()
    {
        var min = new DateTime(2026, 12, 1);
        var max = new DateTime(2026, 12, 31);

        AssertOnly(Validate(Date("d", min.AddDays(-1), min, max)), ProblemCode.DefaultOutOfRange, "d");
        AssertOnly(Validate(Date("d", max.AddDays(1), min, max)), ProblemCode.DefaultOutOfRange, "d");
        AssertNone(Validate(Date("d", min, min, max)));
        AssertNone(Validate(Date("d", max, min, max)));
    }

    [Test]
    public void Date_HasNoMinutePrecisionRule()
    {
        AssertNone(Validate(Date("d", new DateTime(2026, 12, 24))));
    }

    // --- Date and time -----------------------------------------------------------------------------------------

    [Test]
    public void DateTimeNotMinutePrecise_SecondsInTheTime_AreReported()
    {
        AssertOnly(
            Validate(DateTimeField("dt", new DateTime(2026, 12, 24, 10, 30, 15))),
            ProblemCode.TimeNotMinutePrecise,
            "dt"
        );
        AssertOnly(
            Validate(DateTimeField("dt", min: new DateTime(2026, 12, 24, 10, 30, 1))),
            ProblemCode.TimeNotMinutePrecise,
            "dt"
        );
        AssertOnly(
            Validate(DateTimeField("dt", max: new DateTime(2026, 12, 24, 10, 30, 0, 5))),
            ProblemCode.TimeNotMinutePrecise,
            "dt"
        );
    }

    [Test]
    public void DateTimeNotMinutePrecise_WholeMinutesIncludingMidnight_AreFine()
    {
        AssertNone(Validate(DateTimeField("dt", new DateTime(2026, 12, 24, 10, 30, 0))));
        AssertNone(Validate(DateTimeField("dt", new DateTime(2026, 12, 24))));
    }

    [Test]
    public void DateTimeRange_IsChecked()
    {
        var early = new DateTime(2026, 12, 24, 10, 0, 0);
        var late = new DateTime(2026, 12, 24, 11, 0, 0);

        AssertOnly(Validate(DateTimeField("dt", min: late, max: early)), ProblemCode.RangeInvalid, "dt");
        AssertOnly(
            Validate(DateTimeField("dt", early.AddMinutes(-1), early, late)),
            ProblemCode.DefaultOutOfRange,
            "dt"
        );
        AssertNone(Validate(DateTimeField("dt", early, early, late)));
    }

    // --- Duration ----------------------------------------------------------------------------------------------

    [Test]
    public void DurationNegative_NegativeDefaultMinOrMax_IsReported()
    {
        AssertOnly(Validate(Duration("du", TimeSpan.FromSeconds(-1))), ProblemCode.DurationNegative, "du");
        AssertOnly(Validate(Duration("du", min: TimeSpan.FromSeconds(-1))), ProblemCode.DurationNegative, "du");
        AssertOnly(Validate(Duration("du", max: TimeSpan.FromSeconds(-1))), ProblemCode.DurationNegative, "du");
    }

    [Test]
    public void DurationNegative_ZeroAndLongDurations_AreFine()
    {
        AssertNone(Validate(Duration("du", TimeSpan.Zero)));
        AssertNone(Validate(Duration("du", TimeSpan.FromDays(400))));
    }

    [Test]
    public void Duration_AcceptsSeconds_BecauseItHasNoMinutePrecisionRule()
    {
        AssertNone(Validate(Duration("du", new TimeSpan(1, 2, 3, 4))));
    }

    [Test]
    public void DurationRange_IsChecked()
    {
        AssertOnly(
            Validate(Duration("du", min: TimeSpan.FromHours(2), max: TimeSpan.FromHours(1))),
            ProblemCode.RangeInvalid,
            "du"
        );
        AssertOnly(
            Validate(Duration("du", TimeSpan.FromHours(5), TimeSpan.FromHours(1), TimeSpan.FromHours(2))),
            ProblemCode.DefaultOutOfRange,
            "du"
        );
        AssertNone(Validate(Duration("du", TimeSpan.FromHours(1), TimeSpan.FromHours(1), TimeSpan.FromHours(2))));
    }
}
