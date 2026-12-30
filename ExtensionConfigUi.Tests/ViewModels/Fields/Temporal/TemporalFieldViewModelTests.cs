using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.ViewModels.Fields.Temporal;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Fields.Temporal;

[TestFixture]
public class TemporalFieldViewModelTests
{
    private static TimeFieldViewModel Time(object? value, bool required = true)
    {
        var field = new TimeFieldViewModel(
            ExtensionConfigUi.Tests.Validation.Input.InputTestData.Time(required),
            English
        );
        field.Load(value);
        return field;
    }

    private static DateFieldViewModel Date(object? value, bool required = true)
    {
        var field = new DateFieldViewModel(
            ExtensionConfigUi.Tests.Validation.Input.InputTestData.Date(required),
            English
        );
        field.Load(value);
        return field;
    }

    private static DateTimeFieldViewModel DateTimeInput(object? value, bool required = true)
    {
        var field = new DateTimeFieldViewModel(DateTimeField(required), English);
        field.Load(value);
        return field;
    }

    private static DurationFieldViewModel Duration(object? value, bool allowDays = false, bool required = true)
    {
        var field = new DurationFieldViewModel(
            ExtensionConfigUi.Tests.Validation.Input.InputTestData.Duration(required, null, null, allowDays),
            English
        );
        field.Load(value);
        return field;
    }

    private static object? ValueOf(ExtensionConfigUi.ViewModels.Fields.FieldViewModel field)
    {
        field.TryGetValue(out object? value);
        return value;
    }

    [Test]
    public void Time_ShowsHoursAndMinutes()
    {
        TimeFieldViewModel field = Time(new TimeSpan(18, 30, 0));

        Assert.That(field.Time.Hours, Is.EqualTo(18L));
        Assert.That(field.Time.Minutes, Is.EqualTo(30L));
        Assert.That(ValueOf(field), Is.EqualTo(new TimeSpan(18, 30, 0)));
    }

    [Test]
    public void Time_AMissingNumberCountsAsZero()
    {
        TimeFieldViewModel field = Time(null);

        field.Time.Hours = 7;

        Assert.That(ValueOf(field), Is.EqualTo(new TimeSpan(7, 0, 0)));
    }

    [Test]
    public void Time_SecondsOfTheStoredValueStayUntilTheUserChangesTheTime()
    {
        TimeFieldViewModel field = Time(new TimeSpan(18, 30, 15));
        Assert.That(ValueOf(field), Is.EqualTo(new TimeSpan(18, 30, 15)));
        Assert.That(field.HasChangesSinceOpen, Is.False);

        field.Time.Minutes = 31;

        Assert.That(ValueOf(field), Is.EqualTo(new TimeSpan(18, 31, 0)));
        Assert.That(field.HasChangesSinceOpen, Is.True);
    }

    [Test]
    public void Time_BothNumbersEmptyIsNoValue_AndClearEmptiesTheTime()
    {
        TimeFieldViewModel field = Time(new TimeSpan(1, 0, 0), required: false);

        field.Clear();

        Assert.That(ValueOf(field), Is.Null);
        Assert.That(field.Time.Hours, Is.Null);
        Assert.That(field.Validate(), Is.Null);
        Assert.That(Time(null).Validate()!.Code, Is.EqualTo(InputErrorCode.Required));
    }

    [Test]
    public void Time_ANumberOutsideItsLimitIsNoValue()
    {
        TimeFieldViewModel field = Time(new TimeSpan(1, 0, 0));

        field.Time.Hours = 25;
        Assert.That(field.TryGetValue(out object? value), Is.False);
        Assert.That(field.Validate()!.Code, Is.EqualTo(InputErrorCode.OutOfRange));
        field.Time.Hours = 1;
        field.Time.Minutes = 60;

        Assert.That(field.TryGetValue(out value), Is.False);
        Assert.That(field.HasChangesSinceOpen, Is.True);
        field.Time.Minutes = 0;
        Assert.That(field.HasChangesSinceOpen, Is.False);
    }

    [Test]
    public void Date_KeepsOnlyTheDay()
    {
        DateFieldViewModel field = Date(new DateTime(2026, 12, 24, 18, 30, 0));

        Assert.That(field.Date, Is.EqualTo(new DateTime(2026, 12, 24)));
        field.Date = new DateTime(2026, 1, 2, 9, 0, 0);
        Assert.That(ValueOf(field), Is.EqualTo(new DateTime(2026, 1, 2)));
        Assert.That(field.HasChangesSinceOpen, Is.True);
    }

    [Test]
    public void Date_OffersTheRangeToTheCalendar_WithoutTheTimeOfDay()
    {
        var field = new DateFieldViewModel(
            ExtensionConfigUi.Tests.Validation.Input.InputTestData.Date(
                true,
                new DateTime(2026, 12, 5, 8, 0, 0),
                new DateTime(2026, 12, 20, 9, 0, 0)
            ),
            English
        );

        Assert.That(field.Min, Is.EqualTo(new DateTime(2026, 12, 5)));
        Assert.That(field.Max, Is.EqualTo(new DateTime(2026, 12, 20)));
        Assert.That(Date(null, required: false).Min, Is.Null);
    }

    [Test]
    public void Date_RequiredNeedsADay_ClearEmptiesIt()
    {
        Assert.That(Date(null).Validate()!.Code, Is.EqualTo(InputErrorCode.Required));
        DateFieldViewModel optional = Date(new DateTime(2026, 1, 1), required: false);

        optional.Clear();

        Assert.That(ValueOf(optional), Is.Null);
        Assert.That(optional.Validate(), Is.Null);
    }

    [Test]
    public void DateTime_JoinsTheDayAndTheTime()
    {
        DateTimeFieldViewModel field = DateTimeInput(new DateTime(2026, 12, 24, 18, 30, 0));

        Assert.That(field.Date, Is.EqualTo(new DateTime(2026, 12, 24)));
        Assert.That(field.Time.Hours, Is.EqualTo(18L));
        Assert.That(field.Time.Minutes, Is.EqualTo(30L));
        field.Time.Hours = 20;
        Assert.That(ValueOf(field), Is.EqualTo(new DateTime(2026, 12, 24, 20, 30, 0)));
    }

    [Test]
    public void DateTime_WithoutATimeTheDayStartsAtMidnight_WithoutADayTheFieldIsEmpty()
    {
        DateTimeFieldViewModel field = DateTimeInput(null);

        field.Date = new DateTime(2026, 5, 5);
        Assert.That(ValueOf(field), Is.EqualTo(new DateTime(2026, 5, 5)));
        field.Date = null;

        Assert.That(ValueOf(field), Is.Null);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void DateTime_ATimeWithoutADayIsAnError(bool required)
    {
        DateTimeFieldViewModel field = DateTimeInput(null, required);

        field.Time.Hours = 18;

        Assert.That(field.TryGetValue(out _), Is.False);
        Assert.That(field.Validate()!.Code, Is.EqualTo(InputErrorCode.MissingDate));
        field.Date = new DateTime(2026, 5, 5);
        Assert.That(field.Error, Is.Null);
    }

    [Test]
    public void DateTime_SecondsOfTheStoredValueStayUntilTheTimeIsChanged()
    {
        DateTimeFieldViewModel field = DateTimeInput(new DateTime(2026, 12, 24, 18, 30, 45));

        Assert.That(ValueOf(field), Is.EqualTo(new DateTime(2026, 12, 24, 18, 30, 45)));
        field.Time.Minutes = 31;
        Assert.That(ValueOf(field), Is.EqualTo(new DateTime(2026, 12, 24, 18, 31, 0)));
    }

    [Test]
    public void DateTime_ANumberOutsideItsLimitIsNoValue_AndClearEmptiesTheField()
    {
        DateTimeFieldViewModel field = DateTimeInput(new DateTime(2026, 12, 24, 18, 30, 0), required: false);

        field.Time.Minutes = 99;
        Assert.That(field.TryGetValue(out object? value), Is.False);
        field.Clear();

        Assert.That(field.TryGetValue(out value), Is.True);
        Assert.That(value, Is.Null);
        Assert.That(field.Time.Hours, Is.Null);
    }

    [Test]
    public void Duration_WithDaysShowsDaysHoursMinutesAndSeconds()
    {
        DurationFieldViewModel field = Duration(new TimeSpan(1, 2, 3, 4), allowDays: true);

        Assert.That(field.AllowDays, Is.True);
        Assert.That(field.Input.Days, Is.EqualTo(1L));
        Assert.That(field.Input.Hours, Is.EqualTo(2L));
        Assert.That(field.Input.Minutes, Is.EqualTo(3L));
        Assert.That(field.Input.Seconds, Is.EqualTo(4L));
    }

    [Test]
    public void Duration_WithoutDaysTheHoursHaveNoLimit()
    {
        DurationFieldViewModel field = Duration(TimeSpan.FromHours(48));

        Assert.That(field.Input.Days, Is.Null);
        Assert.That(field.Input.Hours, Is.EqualTo(48L));
        field.Input.Hours = 100;
        Assert.That(ValueOf(field), Is.EqualTo(TimeSpan.FromHours(100)));
        Assert.That(field.Validate(), Is.Null);
    }

    [Test]
    public void Duration_WithDaysTheHoursGoOnlyTo23()
    {
        DurationFieldViewModel field = Duration(new TimeSpan(1, 0, 0, 0), allowDays: true);

        field.Input.Hours = 24;

        Assert.That(field.TryGetValue(out object? value), Is.False);
        Assert.That(field.Validate()!.Code, Is.EqualTo(InputErrorCode.OutOfRange));
        field.Input.Hours = 23;
        Assert.That(ValueOf(field), Is.EqualTo(new TimeSpan(1, 23, 0, 0)));
    }

    [Test]
    public void Duration_MinutesAndSecondsGoOnlyTo59()
    {
        DurationFieldViewModel field = Duration(TimeSpan.FromMinutes(5));

        field.Input.Minutes = 60;
        Assert.That(field.TryGetValue(out object? value), Is.False);
        field.Input.Minutes = 5;
        field.Input.Seconds = 60;
        Assert.That(field.TryGetValue(out value), Is.False);
        field.Input.Seconds = -1;
        Assert.That(field.TryGetValue(out value), Is.False);
        field.Input.Seconds = 30;
        Assert.That(ValueOf(field), Is.EqualTo(new TimeSpan(0, 5, 30)));
    }

    [Test]
    public void Duration_AValueThatIsTooLongIsLimited()
    {
        DurationFieldViewModel field = Duration(TimeSpan.FromMinutes(1), allowDays: true);

        field.Input.Days = TimeSpan.MaxValue.Days;
        field.Input.Hours = 23;
        field.Input.Minutes = 59;

        Assert.That(ValueOf(field), Is.EqualTo(TimeSpan.MaxValue));
    }

    [Test]
    public void Duration_ADurationThatIsStoredKeepsItsExactValueUntilAPartChanges()
    {
        TimeSpan stored = new TimeSpan(0, 1, 2, 3) + TimeSpan.FromMilliseconds(500);
        DurationFieldViewModel field = Duration(stored, allowDays: true);

        Assert.That(ValueOf(field), Is.EqualTo(stored));
        Assert.That(field.HasChangesSinceOpen, Is.False);
        field.Input.Seconds = 4;
        Assert.That(ValueOf(field), Is.EqualTo(new TimeSpan(0, 1, 2, 4)));
    }

    [Test]
    public void Duration_RequiredNeedsAValue_ClearEmptiesIt()
    {
        Assert.That(Duration(null).Validate()!.Code, Is.EqualTo(InputErrorCode.Required));
        DurationFieldViewModel optional = Duration(TimeSpan.FromMinutes(1), required: false);

        optional.Clear();

        Assert.That(ValueOf(optional), Is.Null);
        Assert.That(optional.Input.Days, Is.Null);
        Assert.That(optional.Validate(), Is.Null);
        Assert.That(optional.HasChangesSinceOpen, Is.True);
    }

    [Test]
    public void TheNamesOfTheParts_AreInTheLanguageOfTheUser()
    {
        var german = new DurationFieldViewModel(
            ExtensionConfigUi.Tests.Validation.Input.InputTestData.Duration(true, null, null, true),
            German
        );

        Assert.That(german.Units.Days, Is.EqualTo("Tage"));
        Assert.That(german.Units.Hours, Is.EqualTo("Stunden"));
        Assert.That(german.Units.Minutes, Is.EqualTo("Minuten"));
        Assert.That(german.Units.Seconds, Is.EqualTo("Sekunden"));
        Assert.That(Time(null).Units.Hours, Is.EqualTo("Hours"));
        Assert.That(DateTimeInput(null).Units.Minutes, Is.EqualTo("Minutes"));
    }

    [Test]
    public void DateText_IsTheDayInTheLanguageOfTheUser_OrAHint()
    {
        DateFieldViewModel english = Date(new DateTime(2026, 12, 24));
        var german = new DateFieldViewModel(ExtensionConfigUi.Tests.Validation.Input.InputTestData.Date(true), German);
        german.Load(new DateTime(2026, 12, 24));
        DateFieldViewModel empty = Date(null, required: false);

        Assert.That(english.DateText, Is.EqualTo("12/24/2026"));
        Assert.That(german.DateText, Is.EqualTo("24.12.2026"));
        Assert.That(empty.DateText, Is.EqualTo("Pick a date"));
        Assert.That(DateTimeInput(new DateTime(2026, 1, 2, 3, 4, 0)).DateText, Is.EqualTo("1/2/2026"));
    }

    [Test]
    public void DateText_ChangesWithTheDay()
    {
        DateFieldViewModel field = Date(null, required: false);
        System.Collections.Generic.List<string> changes =
            ExtensionConfigUi.Tests.ViewModels.ViewModelTestData.RecordChanges(field);

        field.Date = new DateTime(2026, 5, 5);

        Assert.That(changes, Does.Contain("DateText"));
        Assert.That(field.DateText, Is.EqualTo("5/5/2026"));
    }

    [Test]
    public void TheInputs_HaveTheLimitsOfTheParts()
    {
        Assert.That(Time(null).Time.MaxHours, Is.EqualTo(23L));
        Assert.That(Time(null).Time.MaxMinutes, Is.EqualTo(59L));
        DurationInput withDays = Duration(null, allowDays: true).Input;
        Assert.That(withDays.MaxDays, Is.EqualTo((long)TimeSpan.MaxValue.Days));
        Assert.That(withDays.MaxHours, Is.EqualTo(23L));
        Assert.That(withDays.MaxMinutes, Is.EqualTo(59L));
        Assert.That(withDays.MaxSeconds, Is.EqualTo(59L));
        Assert.That(
            Duration(null, allowDays: false).Input.MaxHours,
            Is.GreaterThan(1000L),
            "hours have no limit without days"
        );
    }

    [Test]
    public void ClearCommand_EmptiesEveryTemporalField()
    {
        TimeFieldViewModel time = Time(new TimeSpan(1, 0, 0), required: false);
        DateFieldViewModel date = Date(new DateTime(2026, 1, 1), required: false);
        DateTimeFieldViewModel dateTime = DateTimeInput(new DateTime(2026, 1, 1, 5, 0, 0), required: false);
        DurationFieldViewModel duration = Duration(TimeSpan.FromMinutes(1), required: false);

        time.ClearCommand.Execute(null);
        date.ClearCommand.Execute(null);
        dateTime.ClearCommand.Execute(null);
        duration.ClearCommand.Execute(null);

        Assert.That(ValueOf(time), Is.Null);
        Assert.That(ValueOf(date), Is.Null);
        Assert.That(ValueOf(dateTime), Is.Null);
        Assert.That(ValueOf(duration), Is.Null);
    }

    [Test]
    public void Duration_APartThatIsSetAgainToTheSameValueIsNoChange()
    {
        DurationFieldViewModel field = Duration(TimeSpan.FromMinutes(5));

        field.Input.Minutes = 5;

        Assert.That(field.HasChangesSinceOpen, Is.False);
    }
}
