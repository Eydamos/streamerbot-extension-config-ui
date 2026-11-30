using System;

namespace ExtensionConfigUi.Validation;

/// <summary>
/// The checks of a single value against the limits of its field. The validator uses them for defaults, the values
/// reader for stored values. They only answer yes or no, what to do about it is up to the caller.
/// </summary>
internal static class ValueChecks
{
    /// <summary>True if the value is not below <paramref name="min"/> and not above <paramref name="max"/> (a missing limit is open).</summary>
    public static bool IsInRange<T>(T value, T? min, T? max)
        where T : struct, IComparable<T> =>
        !(min.HasValue && value.CompareTo(min.Value) < 0) && !(max.HasValue && value.CompareTo(max.Value) > 0);

    /// <summary>
    /// True if the value is the minimum (0 without a minimum) plus a whole number of steps. Decimals are exact, so
    /// steps such as 0.1 do not drift. <paramref name="step"/> has to be greater than 0.
    /// </summary>
    public static bool IsOnStepGrid(decimal value, decimal? min, decimal step) => (value - (min ?? 0m)) % step == 0m;

    /// <summary>True if a time of day has no seconds, the editor only works with whole minutes.</summary>
    public static bool IsWholeMinute(long ticksOfDay) => ticksOfDay % TimeSpan.TicksPerMinute == 0;
}
