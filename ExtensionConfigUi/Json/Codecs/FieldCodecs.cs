using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Codecs;

/// <summary>The codec of every field type. A new field type needs one entry here and nothing else in the JSON code.</summary>
internal static class FieldCodecs
{
    // The fields are created in text order and ByFieldType reads them, so it has to stay below them.
    private const string _outsideRange = "The stored value is outside the minimum and maximum.";

    private static readonly FieldCodec _text = new FieldCodec<TextFieldNode, string>(
        field => field.Default,
        text => text.Trim() is { Length: > 0 } trimmed ? new JValue(trimmed) : JValue.CreateNull(),
        (_, token) =>
            token.Type == JTokenType.String ? Parsed<string>.Ok((string)token!) : Parsed<string>.Bad("Expected a text.")
    );

    private static readonly FieldCodec _integer = new FieldCodec<IntegerFieldNode, long>(
        field => field.Default,
        value => new JValue(value),
        (_, token) =>
            token is JValue { Value: long whole }
                ? Parsed<long>.Ok(whole)
                : Parsed<long>.Bad("Expected a whole number."),
        (field, value, report) => CheckNumber(value, field.Min, field.Max, field.Step, report)
    );

    private static readonly FieldCodec _decimal = new FieldCodec<DecimalFieldNode, decimal>(
        field => field.Default,
        value => new JValue(value),
        (_, token) =>
            token is JValue { Value: long or decimal } number
                ? Parsed<decimal>.Ok(Convert.ToDecimal(number.Value, CultureInfo.InvariantCulture))
                : Parsed<decimal>.Bad("Expected a number."),
        (field, value, report) => CheckNumber(value, field.Min, field.Max, field.Step, report)
    );

    private static readonly FieldCodec _bool = new BoolCodec();

    private static readonly FieldCodec _choice = new FieldCodec<ChoiceFieldNode, string>(
        field => field.Default,
        value => new JValue(value),
        (field, token) =>
            token.Type != JTokenType.String ? Parsed<string>.Bad("Expected a text.")
            : !ChoiceOption.Has(field.Options, (string)token!)
                ? Parsed<string>.Bad("'" + (string)token! + "' is no longer one of the options.")
            : Parsed<string>.Ok((string)token!)
    );

    private static readonly FieldCodec _time = Temporal<TimeFieldNode, TimeSpan>(
        ValueFormat.Time,
        field => field.Default,
        (field, value, report) =>
        {
            CheckRange(value, field.Min, field.Max, report);
            CheckWholeMinute(value.Ticks, report);
        }
    );

    private static readonly FieldCodec _date = Temporal<DateFieldNode, DateTime>(
        ValueFormat.Date,
        field => field.Default,
        (field, value, report) => CheckRange(value, field.Min, field.Max, report),
        date => date.Date
    );

    private static readonly FieldCodec _dateTime = Temporal<DateTimeFieldNode, DateTime>(
        ValueFormat.DateAndTime,
        field => field.Default,
        (field, value, report) =>
        {
            CheckRange(value, field.Min, field.Max, report);
            CheckWholeMinute(value.TimeOfDay.Ticks, report);
        }
    );

    private static readonly FieldCodec _duration = Temporal<DurationFieldNode, TimeSpan>(
        ValueFormat.Duration,
        field => field.Default,
        (field, value, report) =>
        {
            CheckRange(value, field.Min, field.Max, report);
            if (!field.AllowDays && value >= TimeSpan.FromDays(1))
            {
                report("The stored duration has days but the field does not allow days.");
            }
        }
    );

    private static readonly FieldCodec _multiChoice = new MultiChoiceCodec();

    public static IReadOnlyDictionary<Type, FieldCodec> ByFieldType { get; } =
        new Dictionary<Type, FieldCodec>
        {
            [typeof(TextFieldNode)] = _text,
            [typeof(IntegerFieldNode)] = _integer,
            [typeof(DecimalFieldNode)] = _decimal,
            [typeof(BoolFieldNode)] = _bool,
            [typeof(ChoiceFieldNode)] = _choice,
            [typeof(MultiChoiceFieldNode)] = _multiChoice,
            [typeof(TimeFieldNode)] = _time,
            [typeof(DateFieldNode)] = _date,
            [typeof(DateTimeFieldNode)] = _dateTime,
            [typeof(DurationFieldNode)] = _duration,
        };

    private static FieldCodec<TField, T> Temporal<TField, T>(
        TemporalFormat<T> format,
        Func<TField, object?> getDefault,
        Action<TField, T, Action<string>> check,
        Func<T, T>? normalize = null
    )
        where TField : FieldNode
        where T : struct =>
        new FieldCodec<TField, T>(
            getDefault,
            value => new JValue(format.Format(value)),
            (_, token) =>
                token.Type == JTokenType.String && format.TryParse((string?)token, out T value)
                    ? Parsed<T>.Ok(value)
                    : Parsed<T>.Bad("Expected " + format.Expected + "."),
            check,
            normalize
        );

    private static void CheckNumber(decimal value, decimal? min, decimal? max, decimal? step, Action<string> report)
    {
        CheckRange(value, min, max, report);
        if (step is > 0m && !ValueChecks.IsOnStepGrid(value, min, step.Value))
        {
            report("The stored value does not fit the step of the field.");
        }
    }

    private static void CheckRange<T>(T value, T? min, T? max, Action<string> report)
        where T : struct, IComparable<T>
    {
        if (!ValueChecks.IsInRange(value, min, max))
        {
            report(_outsideRange);
        }
    }

    private static void CheckWholeMinute(long ticksOfDay, Action<string> report)
    {
        if (!ValueChecks.IsWholeMinute(ticksOfDay))
        {
            report("The stored value has seconds, the window only edits whole minutes.");
        }
    }

    /// <summary>A bool is never empty, so it is the only codec that does not allow <c>null</c>.</summary>
    private sealed class BoolCodec : FieldCodec<BoolFieldNode, bool>
    {
        public BoolCodec()
            : base(
                field => field.Default,
                value => new JValue(value),
                (_, token) =>
                    token is JValue { Value: bool flag }
                        ? Parsed<bool>.Ok(flag)
                        : Parsed<bool>.Bad("Expected true or false.")
            ) { }

        public override bool AllowsNull => false;
    }
}
