using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Validation;

/// <summary>The rules for the fields: texts, ranges, steps, options and the precision of times.</summary>
internal static class FieldRules
{
    public static void Check(FieldNode field, BuildContext context)
    {
        TextRules.CheckRequired(field.Label, field.Key, "label", context);
        TextRules.CheckOptional(field.Help, field.Key, "help text", context);

        switch (field)
        {
            case TextFieldNode text:
                CheckText(text, context);
                break;
            case IntegerFieldNode integer:
                CheckNumber(integer, context, value => value);
                break;
            case DecimalFieldNode number:
                CheckNumber(number, context, value => value);
                break;
            case ChoiceFieldNode choice:
                CheckChoice(choice, context);
                break;
            case MultiChoiceFieldNode multiChoice:
                CheckMultiChoice(multiChoice, context);
                break;
            case TimeFieldNode time:
                CheckBounds(time, context, CheckTimeOfDay);
                break;
            case DateFieldNode date:
                CheckRange(date.Key, date.Min, date.Max, date.Default, context);
                break;
            case DateTimeFieldNode dateTime:
                CheckBounds(dateTime, context, CheckMinutePrecision);
                break;
            case DurationFieldNode duration:
                CheckBounds(duration, context, CheckDurationValue);
                break;
        }
    }

    private static void CheckText(TextFieldNode field, BuildContext context)
    {
        if (field.Default is not null && string.IsNullOrWhiteSpace(field.Default))
        {
            context.Add(ProblemCode.TextDefaultEmpty, field.Key, "The default text must not be empty or only spaces.");
        }

        if (field.MultilineLines < 1)
        {
            context.Add(ProblemCode.MultilineInvalid, field.Key, "A multiline text needs at least 1 line.");
        }
    }

    // Every long is exact as a decimal, so the grid check never rounds.
    private static void CheckNumber<T>(NumberFieldNode<T> field, BuildContext context, Func<T, decimal> toDecimal)
        where T : struct, IComparable<T>
    {
        CheckRange(field.Key, field.Min, field.Max, field.Default, context);
        CheckStep(
            field.Key,
            ToDecimal(field.Min, toDecimal),
            ToDecimal(field.Step, toDecimal),
            ToDecimal(field.Default, toDecimal),
            context
        );
    }

    private static decimal? ToDecimal<T>(T? value, Func<T, decimal> toDecimal)
        where T : struct => value.HasValue ? toDecimal(value.Value) : null;

    private static void CheckStep(string key, decimal? min, decimal? step, decimal? defaultValue, BuildContext context)
    {
        if (!step.HasValue)
        {
            return;
        }

        if (step.Value <= 0m)
        {
            context.Add(ProblemCode.StepInvalid, key, "The step must be greater than 0.");
        }
        else if (defaultValue.HasValue && (defaultValue.Value - (min ?? 0m)) % step.Value != 0m)
        {
            context.Add(
                ProblemCode.DefaultOffStepGrid,
                key,
                "The default does not fit the step. It has to be the minimum (or 0 without a minimum) plus a whole number of steps."
            );
        }
    }

    private static void CheckRange<T>(string key, T? min, T? max, T? defaultValue, BuildContext context)
        where T : struct, IComparable<T>
    {
        if (min.HasValue && max.HasValue && min.Value.CompareTo(max.Value) > 0)
        {
            context.Add(ProblemCode.RangeInvalid, key, "The minimum is greater than the maximum.");
        }

        if (
            defaultValue.HasValue
            && (
                (min.HasValue && defaultValue.Value.CompareTo(min.Value) < 0)
                || (max.HasValue && defaultValue.Value.CompareTo(max.Value) > 0)
            )
        )
        {
            context.Add(
                ProblemCode.DefaultOutOfRange,
                key,
                "The default is outside the range of the minimum and the maximum."
            );
        }
    }

    // Checks every single value with checkValue, then the range of all three.
    private static void CheckBounds<T>(
        RangeFieldNode<T> field,
        BuildContext context,
        Action<string, string, T, BuildContext> checkValue
    )
        where T : struct, IComparable<T>
    {
        foreach ((string name, T? value) in field.Bounds())
        {
            if (value.HasValue)
            {
                checkValue(field.Key, name, value.Value, context);
            }
        }

        CheckRange(field.Key, field.Min, field.Max, field.Default, context);
    }

    private static void CheckTimeOfDay(string key, string name, TimeSpan value, BuildContext context)
    {
        if (value < TimeSpan.Zero || value >= TimeSpan.FromDays(1))
        {
            context.Add(
                ProblemCode.TimeOutOfDay,
                key,
                "The " + name + " is not a time of day, it has to be from 00:00 to 23:59."
            );
        }

        CheckMinutePrecision(key, name, value.Ticks, context);
    }

    private static void CheckMinutePrecision(string key, string name, DateTime value, BuildContext context) =>
        CheckMinutePrecision(key, name, value.TimeOfDay.Ticks, context);

    private static void CheckMinutePrecision(string key, string name, long ticksOfDay, BuildContext context)
    {
        if (ticksOfDay % TimeSpan.TicksPerMinute != 0)
        {
            context.Add(
                ProblemCode.TimeNotMinutePrecise,
                key,
                "The " + name + " must be a whole minute, seconds are not supported."
            );
        }
    }

    private static void CheckDurationValue(string key, string name, TimeSpan value, BuildContext context)
    {
        if (value < TimeSpan.Zero)
        {
            context.Add(ProblemCode.DurationNegative, key, "The " + name + " of a duration must not be negative.");
        }
    }

    private static void CheckChoice(ChoiceFieldNode field, BuildContext context)
    {
        CheckOptions(field.Key, field.Options, context);
        if (field.Default is not null && !field.Options.Any(option => option.Value == field.Default))
        {
            context.Add(
                ProblemCode.DefaultNotAnOption,
                field.Key,
                "The default '" + field.Default + "' is not one of the options."
            );
        }
    }

    private static void CheckMultiChoice(MultiChoiceFieldNode field, BuildContext context)
    {
        CheckOptions(field.Key, field.Options, context);
        CheckSelectionRange(field, context);

        if (field.Required && field.MinSelected == 0)
        {
            context.Add(
                ProblemCode.SelectionMinZeroOnRequired,
                field.Key,
                "A required choice needs at least 1 chosen option, the minimum cannot be 0."
            );
        }

        if (field.Default is not null)
        {
            CheckSelectionDefault(field, field.Default, context);
        }
    }

    private static void CheckSelectionRange(MultiChoiceFieldNode field, BuildContext context)
    {
        if (field.MinSelected < 0 || field.MaxSelected < 0)
        {
            AddSelectionRange(field, "The minimum and the maximum of chosen options must not be negative.", context);
            return;
        }

        if (field.MinSelected > field.MaxSelected)
        {
            AddSelectionRange(field, "The minimum of chosen options is greater than the maximum.", context);
        }

        if (field.MinSelected > field.Options.Count)
        {
            AddSelectionRange(field, "The minimum of chosen options is greater than the number of options.", context);
        }

        if (field.MaxSelected > field.Options.Count)
        {
            AddSelectionRange(field, "The maximum of chosen options is greater than the number of options.", context);
        }
    }

    private static void AddSelectionRange(MultiChoiceFieldNode field, string message, BuildContext context) =>
        context.Add(ProblemCode.SelectionRangeInvalid, field.Key, message);

    private static void CheckSelectionDefault(
        MultiChoiceFieldNode field,
        IReadOnlyList<string> defaults,
        BuildContext context
    )
    {
        string[] distinct = defaults.Distinct(StringComparer.Ordinal).ToArray();
        foreach (string value in distinct)
        {
            if (!field.Options.Any(option => option.Value == value))
            {
                context.Add(
                    ProblemCode.DefaultNotAnOption,
                    field.Key,
                    "The default '" + value + "' is not one of the options."
                );
            }
        }

        if (distinct.Length != defaults.Count)
        {
            context.Add(
                ProblemCode.SelectionDefaultDuplicate,
                field.Key,
                "The default lists an option more than once."
            );
        }

        int effectiveMinimum = field.MinSelected ?? (field.Required ? 1 : 0);
        if (defaults.Count < effectiveMinimum)
        {
            context.Add(
                ProblemCode.SelectionDefaultOutOfRange,
                field.Key,
                "The default has fewer options than the minimum of " + effectiveMinimum + "."
            );
        }

        if (field.MaxSelected.HasValue && defaults.Count > field.MaxSelected.Value)
        {
            context.Add(
                ProblemCode.SelectionDefaultOutOfRange,
                field.Key,
                "The default has more options than the maximum of " + field.MaxSelected.Value + "."
            );
        }
    }

    private static void CheckOptions(string key, IReadOnlyList<ChoiceOption> options, BuildContext context)
    {
        if (options.Count == 0)
        {
            context.Add(ProblemCode.OptionsMissing, key, "The field needs at least one option.");
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var reported = new HashSet<string>(StringComparer.Ordinal);
        foreach (ChoiceOption option in options)
        {
            TextRules.CheckRequired(option.Label, key, "label of the option '" + option.Value + "'", context);

            if (
                option.Value.Length == 0
                || char.IsWhiteSpace(option.Value[0])
                || char.IsWhiteSpace(option.Value[option.Value.Length - 1])
            )
            {
                context.Add(
                    ProblemCode.OptionValueInvalid,
                    key,
                    "The option value '" + option.Value + "' must not be empty and must not start or end with a space."
                );
            }

            if (!seen.Add(option.Value) && reported.Add(option.Value))
            {
                context.Add(
                    ProblemCode.OptionValueDuplicate,
                    key,
                    "The option value '" + option.Value + "' is used more than once."
                );
            }
        }
    }
}
