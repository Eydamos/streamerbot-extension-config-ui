using System;
using System.Globalization;

namespace ExtensionConfigUi.Json.Codecs;

/// <summary>
/// The text forms of the date and time values in the stored JSON: <c>18:30:00</c>, <c>2026-12-24</c>,
/// <c>2026-12-24T18:30:00</c> and <c>01:30:00</c> (<c>1.02:00:00</c> over a day). Local time without a time zone, no
/// fractions of a second, always the invariant culture.
/// </summary>
internal static class ValueFormat
{
    private const string _timeFormat = @"hh\:mm\:ss";
    private const string _dateFormat = "yyyy-MM-dd";
    private const string _dateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss";
    private const string _durationFormat = "c";

    public static TemporalFormat<TimeSpan> Time { get; } =
        new(
            value => value.ToString(_timeFormat, CultureInfo.InvariantCulture),
            (string? text, out TimeSpan value) =>
                TimeSpan.TryParseExact(text, _timeFormat, CultureInfo.InvariantCulture, out value),
            "a time such as 18:30:00"
        );

    public static TemporalFormat<DateTime> Date { get; } =
        new(
            value => value.ToString(_dateFormat, CultureInfo.InvariantCulture),
            (string? text, out DateTime value) =>
                DateTime.TryParseExact(text, _dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out value),
            "a date such as 2026-12-24"
        );

    public static TemporalFormat<DateTime> DateAndTime { get; } =
        new(
            value => value.ToString(_dateTimeFormat, CultureInfo.InvariantCulture),
            (string? text, out DateTime value) =>
                DateTime.TryParseExact(
                    text,
                    _dateTimeFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out value
                ),
            "a date and time such as 2026-12-24T18:30:00"
        );

    public static TemporalFormat<TimeSpan> Duration { get; } =
        new(
            value => value.ToString(_durationFormat, CultureInfo.InvariantCulture),
            TryParseDuration,
            "a duration such as 01:30:00"
        );

    // Only the exact written form is accepted (the format "c" alone also takes shorter forms such as "1:2"), so
    // negative values and fractions of a second are rejected too.
    private static bool TryParseDuration(string? text, out TimeSpan value)
    {
        if (
            TimeSpan.TryParseExact(text, _durationFormat, CultureInfo.InvariantCulture, out value)
            && value >= TimeSpan.Zero
            && value.ToString(_durationFormat, CultureInfo.InvariantCulture) == text
        )
        {
            return true;
        }

        value = TimeSpan.Zero;
        return false;
    }
}
