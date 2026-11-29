using System;
using System.Globalization;

namespace ExtensionConfigUi.Json;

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

    public static string FormatTime(TimeSpan value) => value.ToString(_timeFormat, CultureInfo.InvariantCulture);

    public static bool TryParseTime(string? text, out TimeSpan value) =>
        TimeSpan.TryParseExact(text, _timeFormat, CultureInfo.InvariantCulture, out value);

    public static string FormatDate(DateTime value) => value.ToString(_dateFormat, CultureInfo.InvariantCulture);

    public static bool TryParseDate(string? text, out DateTime value) =>
        DateTime.TryParseExact(text, _dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);

    public static string FormatDateTime(DateTime value) =>
        value.ToString(_dateTimeFormat, CultureInfo.InvariantCulture);

    public static bool TryParseDateTime(string? text, out DateTime value) =>
        DateTime.TryParseExact(text, _dateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);

    public static string FormatDuration(TimeSpan value) =>
        value.ToString(_durationFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Parses a duration. Only the exact written form is accepted (the format <c>c</c> alone also takes shorter forms
    /// such as <c>1:2</c>), so negative values and fractions of a second are rejected too.
    /// </summary>
    public static bool TryParseDuration(string? text, out TimeSpan value)
    {
        if (
            TimeSpan.TryParseExact(text, _durationFormat, CultureInfo.InvariantCulture, out value)
            && value >= TimeSpan.Zero
            && FormatDuration(value) == text
        )
        {
            return true;
        }

        value = TimeSpan.Zero;
        return false;
    }
}
