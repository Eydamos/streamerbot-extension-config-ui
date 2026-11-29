using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model;
using ExtensionConfigUi.Validation;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

/// <summary>Reads the stored value of one field and reports what is wrong with it as warnings.</summary>
internal sealed class FieldValueReader
{
    private readonly List<ConfigWarning> _warnings;

    public FieldValueReader(List<ConfigWarning> warnings)
    {
        _warnings = warnings;
    }

    /// <summary>The value of the field in the type of <see cref="ConfigValues"/>, or <c>null</c> if it is empty.</summary>
    public object? Read(FieldNode field, JObject obj)
    {
        object? fallback = ConfigValues.DefaultOf(field);
        if (!obj.TryGetValue(field.Key, StringComparison.Ordinal, out JToken? token))
        {
            return fallback;
        }

        if (token.Type == JTokenType.Null)
        {
            return ReadNull(field, fallback);
        }

        if (field is MultiChoiceFieldNode multi)
        {
            return ReadMultiChoice(multi, token, fallback);
        }

        string? problem = Convert(field, token, out object? value);
        if (problem is not null)
        {
            Warn(ConfigWarningCode.InvalidValue, field.Key, problem + " The default is used.");
            return fallback;
        }

        CheckLimits(field, value!);
        return value;
    }

    private object? ReadNull(FieldNode field, object? fallback)
    {
        if (!field.Required)
        {
            return null;
        }

        Warn(
            ConfigWarningCode.InvalidValue,
            field.Key,
            "The stored value is empty but the field is required. The default is used."
        );
        return fallback;
    }

    private static string? Convert(FieldNode field, JToken token, out object? value)
    {
        value = null;
        object? raw = token is JValue jValue ? jValue.Value : null;
        switch (field)
        {
            case TextFieldNode when token.Type == JTokenType.String:
                value = raw;
                return null;
            case TextFieldNode:
                return "Expected a text.";
            case IntegerFieldNode when raw is long whole && token.Type == JTokenType.Integer:
                value = whole;
                return null;
            case IntegerFieldNode:
                return "Expected a whole number.";
            case DecimalFieldNode when raw is long whole:
                value = (decimal)whole;
                return null;
            case DecimalFieldNode when raw is decimal number:
                value = number;
                return null;
            case DecimalFieldNode:
                return "Expected a number.";
            case BoolFieldNode when raw is bool flag:
                value = flag;
                return null;
            case BoolFieldNode:
                return "Expected true or false.";
            case ChoiceFieldNode choice:
                return ConvertChoice(choice, raw as string, out value);
            case TimeFieldNode:
                return ConvertText<TimeSpan>(
                    raw as string,
                    ValueFormat.TryParseTime,
                    "a time such as 18:30:00",
                    out value
                );
            case DateFieldNode:
                return ConvertText<DateTime>(
                    raw as string,
                    ValueFormat.TryParseDate,
                    "a date such as 2026-12-24",
                    out value
                );
            case DateTimeFieldNode:
                return ConvertText<DateTime>(
                    raw as string,
                    ValueFormat.TryParseDateTime,
                    "a date and time such as 2026-12-24T18:30:00",
                    out value
                );
            case DurationFieldNode:
                return ConvertText<TimeSpan>(
                    raw as string,
                    ValueFormat.TryParseDuration,
                    "a duration such as 01:30:00",
                    out value
                );
            default:
                return "The field type is not supported.";
        }
    }

    private static string? ConvertChoice(ChoiceFieldNode field, string? text, out object? value)
    {
        value = null;
        if (text is null)
        {
            return "Expected a text.";
        }

        if (field.Options.All(option => option.Value != text))
        {
            return "'" + text + "' is no longer one of the options.";
        }

        value = text;
        return null;
    }

    private delegate bool TryParse<T>(string? text, out T value);

    private static string? ConvertText<T>(string? text, TryParse<T> parse, string expected, out object? value)
        where T : struct
    {
        value = null;
        if (!parse(text, out T parsed))
        {
            return "Expected " + expected + ".";
        }

        value = parsed;
        return null;
    }

    private object? ReadMultiChoice(MultiChoiceFieldNode field, JToken token, object? fallback)
    {
        if (token is not JArray array || array.Any(item => item.Type != JTokenType.String))
        {
            Warn(ConfigWarningCode.InvalidValue, field.Key, "Expected a list of option values. The default is used.");
            return fallback;
        }

        var stored = array.Select(item => (string)item!).ToList();
        var removed = stored
            .Distinct(StringComparer.Ordinal)
            .Where(value => field.Options.All(option => option.Value != value))
            .ToList();
        if (removed.Count > 0)
        {
            Warn(
                ConfigWarningCode.OptionRemoved,
                field.Key,
                "The options "
                    + string.Join(", ", removed.Select(value => "'" + value + "'"))
                    + " no longer exist and were removed."
            );
        }

        var chosen = field
            .Options.Select(option => option.Value)
            .Where(value => stored.Contains(value, StringComparer.Ordinal))
            .ToList();
        if (chosen.Count == 0)
        {
            // An empty list counts like null, a list whose options are all gone leaves a required field at its default.
            return stored.Count == 0 ? ReadNull(field, fallback)
                : field.Required ? fallback
                : null;
        }

        int minimum = field.MinSelected ?? (field.Required ? 1 : 0);
        if (chosen.Count < minimum || (field.MaxSelected.HasValue && chosen.Count > field.MaxSelected.Value))
        {
            Warn(
                ConfigWarningCode.ValueOutOfRange,
                field.Key,
                "The number of chosen options is outside the limits of the field."
            );
        }

        return chosen;
    }

    private void CheckLimits(FieldNode field, object value)
    {
        switch (field)
        {
            case IntegerFieldNode integer:
                CheckNumber(field.Key, (long)value, integer.Min, integer.Max, integer.Step);
                break;
            case DecimalFieldNode number:
                CheckNumber(field.Key, (decimal)value, number.Min, number.Max, number.Step);
                break;
            case TimeFieldNode time:
                CheckRange(field.Key, (TimeSpan)value, time.Min, time.Max);
                CheckMinutes(field.Key, ((TimeSpan)value).Ticks);
                break;
            case DateFieldNode date:
                CheckRange(field.Key, (DateTime)value, date.Min, date.Max);
                break;
            case DateTimeFieldNode dateTime:
                CheckRange(field.Key, (DateTime)value, dateTime.Min, dateTime.Max);
                CheckMinutes(field.Key, ((DateTime)value).TimeOfDay.Ticks);
                break;
            case DurationFieldNode duration:
                CheckRange(field.Key, (TimeSpan)value, duration.Min, duration.Max);
                if (!duration.AllowDays && (TimeSpan)value >= TimeSpan.FromDays(1))
                {
                    Warn(
                        ConfigWarningCode.ValueOutOfRange,
                        field.Key,
                        "The stored duration has days but the field does not allow days."
                    );
                }

                break;
        }
    }

    private void CheckNumber(string key, decimal value, decimal? min, decimal? max, decimal? step)
    {
        CheckRange(key, value, min, max);
        if (step is > 0m && !ValueChecks.IsOnStepGrid(value, min, step.Value))
        {
            Warn(ConfigWarningCode.ValueOutOfRange, key, "The stored value does not fit the step of the field.");
        }
    }

    private void CheckNumber(string key, long value, long? min, long? max, long? step) =>
        CheckNumber(key, value, ToDecimal(min), ToDecimal(max), ToDecimal(step));

    private static decimal? ToDecimal(long? value) => value.HasValue ? value.Value : null;

    private void CheckRange<T>(string key, T value, T? min, T? max)
        where T : struct, IComparable<T>
    {
        if (!ValueChecks.IsInRange(value, min, max))
        {
            Warn(ConfigWarningCode.ValueOutOfRange, key, "The stored value is outside the minimum and maximum.");
        }
    }

    private void CheckMinutes(string key, long ticksOfDay)
    {
        if (ticksOfDay % TimeSpan.TicksPerMinute != 0)
        {
            Warn(
                ConfigWarningCode.ValueOutOfRange,
                key,
                "The stored value has seconds, the window only edits whole minutes."
            );
        }
    }

    private void Warn(ConfigWarningCode code, string key, string message) =>
        _warnings.Add(new ConfigWarning(code, message, key));
}
