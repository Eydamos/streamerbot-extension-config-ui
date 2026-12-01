using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Validation.Input.Rules;

/// <summary>
/// Checks the value of a field against the rules of the field. The value has the type of the field, as in
/// <c>ConfigValues</c>: <c>long</c>, <c>decimal</c>, <c>bool</c>, <c>string</c>, a list of strings, <c>TimeSpan</c> or
/// <c>DateTime</c>. <c>null</c> means that the field is empty. A text that is no number never gets here, the parser
/// finds it first.
/// </summary>
internal static class InputRules
{
    /// <summary>Returns the first error of the value, or <c>null</c> if the value is valid.</summary>
    public static InputError? Check(FieldNode field, object? value)
    {
        Guard.NotNull(field, nameof(field));
        return field switch
        {
            TextFieldNode text => CheckText(text, (string?)value),
            IntegerFieldNode integer => CheckNumber(integer, (long?)value, integer.Min, integer.Max, integer.Step),
            DecimalFieldNode number => CheckNumber(number, (decimal?)value, number.Min, number.Max, number.Step),
            BoolFieldNode => null,
            ChoiceFieldNode choice => ChoiceInputRules.CheckChoice(choice, (string?)value),
            MultiChoiceFieldNode multi => ChoiceInputRules.CheckMultiChoice(multi, (IReadOnlyList<string>?)value),
            TimeFieldNode time => TemporalInputRules.CheckTime(time, (TimeSpan?)value),
            DateFieldNode date => TemporalInputRules.CheckDate(date, (DateTime?)value),
            DateTimeFieldNode dateTime => TemporalInputRules.CheckDateTime(dateTime, (DateTime?)value),
            DurationFieldNode duration => TemporalInputRules.CheckDuration(duration, (TimeSpan?)value),
            _ => throw new ArgumentException("Unknown type of field: " + field.GetType().Name, nameof(field)),
        };
    }

    private static InputError? CheckText(TextFieldNode field, string? value) =>
        field.Required && string.IsNullOrWhiteSpace(value) ? new InputError(InputErrorCode.Required, field.Key) : null;

    private static InputError? CheckNumber(FieldNode field, decimal? value, decimal? min, decimal? max, decimal? step)
    {
        if (value is null)
        {
            return field.Required ? new InputError(InputErrorCode.Required, field.Key) : null;
        }

        return NumberInputRules.Check(field.Key, value.Value, min, max, step);
    }
}
