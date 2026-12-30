using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Validation.Input.Rules;

/// <summary>
/// The rules for the parts of a time or a duration. The user types them as separate numbers (days, hours, minutes and
/// seconds), so each part has its own limit.
/// </summary>
internal static class TimePartRules
{
    /// <summary>The largest value of the minutes and the seconds of a time or a duration.</summary>
    public const long MaxMinutesOrSeconds = 59;

    /// <summary>The largest value of the hours of a time of day.</summary>
    public const long MaxHoursOfTime = 23;

    /// <summary>The largest value of the hours of a duration. With days there are at most 23 hours, otherwise the hours have no limit.</summary>
    public static long? MaxHoursOf(DurationFieldNode field) => field.AllowDays ? MaxHoursOfTime : null;

    /// <summary>Checks one typed part, which must be 0 or more and at most <paramref name="max"/>.</summary>
    public static InputError? Check(string key, long value, long? max) => RangeRule.Check(key, value, 0L, max);
}
