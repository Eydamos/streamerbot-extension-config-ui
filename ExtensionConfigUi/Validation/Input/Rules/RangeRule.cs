using System;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Validation.Input.Rules;

/// <summary>The check of a value against a minimum and a maximum, for every type that can be ordered. Both limits are inclusive.</summary>
internal static class RangeRule
{
    /// <summary>
    /// Checks the value. The error depends on the limits of the field: if both are set, the text names both, so the user
    /// sees the whole range at once.
    /// </summary>
    public static InputError? Check<T>(string key, T value, T? min, T? max)
        where T : struct, IComparable<T>
    {
        if (ValueChecks.IsInRange(value, min, max))
        {
            return null;
        }

        if (min.HasValue && max.HasValue)
        {
            return new InputError(InputErrorCode.OutOfRange, key, min.Value, max.Value);
        }

        return min.HasValue && value.CompareTo(min.Value) < 0
            ? new InputError(InputErrorCode.BelowMin, key, min.Value)
            : new InputError(InputErrorCode.AboveMax, key, max.GetValueOrDefault());
    }
}
