using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Validation.Input.Rules;

/// <summary>
/// The rules for time, date, date and time, and duration. A duration is typed in parts (days, hours, minutes and
/// seconds), so there is also a rule for a single part.
/// </summary>
internal static class TemporalInputRules
{
    /// <summary>The largest value of the minutes and the seconds of a time or a duration.</summary>
    public const long MaxMinutesOrSeconds = 59;

    /// <summary>The largest value of the hours of a time of day.</summary>
    public const long MaxHoursOfTime = 23;

    /// <summary>The largest value of the hours of a duration. With days there are at most 23 hours, otherwise the hours have no limit.</summary>
    public static long? MaxHoursOf(DurationFieldNode field) => field.AllowDays ? MaxHoursOfTime : null;

    public static InputError? CheckTime(TimeFieldNode field, TimeSpan? value) =>
        CheckRange(field, value, field.Min, field.Max);

    /// <summary>A date is compared as a day: the time of day of the value and of the limits does not count.</summary>
    public static InputError? CheckDate(DateFieldNode field, DateTime? value) =>
        value is null
            ? Required(field)
            : RangeRule.Check(field.Key, value.Value.Date, field.Min?.Date, field.Max?.Date);

    public static InputError? CheckDateTime(DateTimeFieldNode field, DateTime? value) =>
        CheckRange(field, value, field.Min, field.Max);

    public static InputError? CheckDuration(DurationFieldNode field, TimeSpan? value) =>
        CheckRange(field, value, field.Min, field.Max);

    /// <summary>Checks one typed part, which must be 0 or more and at most <paramref name="max"/>.</summary>
    public static InputError? CheckPart(string key, long value, long? max) => RangeRule.Check(key, value, 0L, max);

    private static InputError? CheckRange<T>(FieldNode field, T? value, T? min, T? max)
        where T : struct, IComparable<T> =>
        value is null ? Required(field) : RangeRule.Check(field.Key, value.Value, min, max);

    private static InputError? Required(FieldNode field) =>
        field.Required ? new InputError(InputErrorCode.Required, field.Key) : null;
}
