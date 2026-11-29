using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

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
                CheckIntegerNumber(integer, context);
                break;
            case DecimalFieldNode number:
                CheckDecimalNumber(number, context);
                break;
            case ChoiceFieldNode choice:
                CheckChoice(choice, context);
                break;
            case MultiChoiceFieldNode multiChoice:
                CheckMultiChoice(multiChoice, context);
                break;
            case TimeFieldNode time:
                CheckTimeOfDay(time, context);
                break;
            case DateFieldNode date:
                CheckRange(date.Key, date.Min, date.Max, date.Default, context);
                break;
            case DateTimeFieldNode dateTime:
                CheckDateTime(dateTime, context);
                break;
            case DurationFieldNode duration:
                CheckDuration(duration, context);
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

    private static void CheckIntegerNumber(IntegerFieldNode field, BuildContext context)
    {
        CheckRange(field.Key, field.Min, field.Max, field.Default, context);
        CheckStep(field.Key, ToDecimal(field.Min), ToDecimal(field.Step), ToDecimal(field.Default), context);
    }

    private static void CheckDecimalNumber(DecimalFieldNode field, BuildContext context)
    {
        CheckRange(field.Key, field.Min, field.Max, field.Default, context);
        CheckStep(field.Key, field.Min, field.Step, field.Default, context);
    }

    // Every long is exact as a decimal, so the grid check never rounds.
    private static decimal? ToDecimal(long? value) => value.HasValue ? value.Value : null;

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

    private static void CheckTimeOfDay(TimeFieldNode field, BuildContext context)
    {
        foreach (
            (string name, TimeSpan? value) in new[]
            {
                ("default", field.Default),
                ("minimum", field.Min),
                ("maximum", field.Max),
            }
        )
        {
            if (value.HasValue && (value.Value < TimeSpan.Zero || value.Value >= TimeSpan.FromDays(1)))
            {
                context.Add(
                    ProblemCode.TimeOutOfDay,
                    field.Key,
                    "The " + name + " is not a time of day, it has to be from 00:00 to 23:59."
                );
            }

            if (value.HasValue)
            {
                CheckMinutePrecision(field.Key, name, value.Value.Ticks, context);
            }
        }

        CheckRange(field.Key, field.Min, field.Max, field.Default, context);
    }

    private static void CheckDateTime(DateTimeFieldNode field, BuildContext context)
    {
        foreach (
            (string name, DateTime? value) in new[]
            {
                ("default", field.Default),
                ("minimum", field.Min),
                ("maximum", field.Max),
            }
        )
        {
            if (value.HasValue)
            {
                CheckMinutePrecision(field.Key, name, value.Value.TimeOfDay.Ticks, context);
            }
        }

        CheckRange(field.Key, field.Min, field.Max, field.Default, context);
    }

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

    private static void CheckDuration(DurationFieldNode field, BuildContext context)
    {
        foreach (
            (string name, TimeSpan? value) in new[]
            {
                ("default", field.Default),
                ("minimum", field.Min),
                ("maximum", field.Max),
            }
        )
        {
            if (value.HasValue && value.Value < TimeSpan.Zero)
            {
                context.Add(
                    ProblemCode.DurationNegative,
                    field.Key,
                    "The " + name + " of a duration must not be negative."
                );
            }
        }

        CheckRange(field.Key, field.Min, field.Max, field.Default, context);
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
        int optionCount = field.Options.Count;

        if (field.MinSelected < 0 || field.MaxSelected < 0)
        {
            context.Add(
                ProblemCode.SelectionRangeInvalid,
                field.Key,
                "The minimum and the maximum of chosen options must not be negative."
            );
        }
        else
        {
            if (field.MinSelected > field.MaxSelected)
            {
                context.Add(
                    ProblemCode.SelectionRangeInvalid,
                    field.Key,
                    "The minimum of chosen options is greater than the maximum."
                );
            }

            if (field.MinSelected > optionCount)
            {
                context.Add(
                    ProblemCode.SelectionRangeInvalid,
                    field.Key,
                    "The minimum of chosen options is greater than the number of options."
                );
            }

            if (field.MaxSelected > optionCount)
            {
                context.Add(
                    ProblemCode.SelectionRangeInvalid,
                    field.Key,
                    "The maximum of chosen options is greater than the number of options."
                );
            }
        }

        if (field.Required && field.MinSelected == 0)
        {
            context.Add(
                ProblemCode.SelectionMinZeroOnRequired,
                field.Key,
                "A required choice needs at least 1 chosen option, the minimum cannot be 0."
            );
        }

        if (field.Default is null)
        {
            return;
        }

        foreach (string value in field.Default.Distinct(StringComparer.Ordinal))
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

        if (field.Default.Distinct(StringComparer.Ordinal).Count() != field.Default.Count)
        {
            context.Add(
                ProblemCode.SelectionDefaultDuplicate,
                field.Key,
                "The default lists an option more than once."
            );
        }

        int effectiveMinimum = field.MinSelected ?? (field.Required ? 1 : 0);
        if (field.Default.Count < effectiveMinimum)
        {
            context.Add(
                ProblemCode.SelectionDefaultOutOfRange,
                field.Key,
                "The default has fewer options than the minimum of " + effectiveMinimum + "."
            );
        }

        if (field.MaxSelected.HasValue && field.Default.Count > field.MaxSelected.Value)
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
