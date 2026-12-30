using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Validation.Input.Rules;

/// <summary>The rules for whole numbers and decimal numbers. A whole number is checked as a decimal, which holds every <c>long</c> exactly.</summary>
internal static class NumberInputRules
{
    /// <summary>Checks the range, then the step. The step is counted from the minimum, or from 0 if there is no minimum.</summary>
    public static InputError? Check(string key, decimal value, decimal? min, decimal? max, decimal? step)
    {
        InputError? outOfRange = RangeRule.Check(key, value, min, max);
        if (outOfRange is not null)
        {
            return outOfRange;
        }

        return step is > 0m && !ValueChecks.IsOnStepGrid(value, min, step.Value)
            ? new InputError(InputErrorCode.NotOnStep, key, step.Value, min ?? 0m)
            : null;
    }
}
