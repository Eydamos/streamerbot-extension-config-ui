using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Validation.Input.Rules;

/// <summary>
/// Checks the value of a field against the rules of the field. The value has the type of the field, as in
/// <c>ConfigValues</c>: <c>long</c>, <c>decimal</c>, <c>bool</c>, <c>string</c>, a list of strings, <c>TimeSpan</c> or
/// <c>DateTime</c>. A text that is no number never gets here, the parser finds it first.
/// </summary>
internal static class InputRules
{
    /// <summary>
    /// Returns the first error of the value, or <c>null</c> if the value is valid. An empty value (no value, a text of
    /// only spaces, no chosen option) is an error for a required field and valid for any other field. The other rules
    /// only see values that are not empty.
    /// </summary>
    public static InputError? Check(FieldNode field, object? value)
    {
        Guard.NotNull(field, nameof(field));
        if (IsEmpty(value))
        {
            return field.Required ? new InputError(InputErrorCode.Required, field.Key) : null;
        }

        return field switch
        {
            TextFieldNode or BoolFieldNode => null,
            IntegerFieldNode integer => NumberInputRules.Check(
                integer.Key,
                (long)value!,
                integer.Min,
                integer.Max,
                integer.Step
            ),
            DecimalFieldNode number => NumberInputRules.Check(
                number.Key,
                (decimal)value!,
                number.Min,
                number.Max,
                number.Step
            ),
            ChoiceFieldNode choice => ChoiceInputRules.CheckChoice(choice, (string)value!),
            MultiChoiceFieldNode multi => ChoiceInputRules.CheckMultiChoice(multi, (IReadOnlyList<string>)value!),
            TimeFieldNode time => RangeRule.Check(time.Key, (TimeSpan)value!, time.Min, time.Max),
            DateFieldNode date => RangeRule.Check(date.Key, ((DateTime)value!).Date, date.Min?.Date, date.Max?.Date),
            DateTimeFieldNode dateTime => RangeRule.Check(dateTime.Key, (DateTime)value!, dateTime.Min, dateTime.Max),
            DurationFieldNode duration => RangeRule.Check(duration.Key, (TimeSpan)value!, duration.Min, duration.Max),
            _ => throw new ArgumentException("Unknown type of field: " + field.GetType().Name, nameof(field)),
        };
    }

    private static bool IsEmpty(object? value) =>
        value switch
        {
            null => true,
            string text => string.IsNullOrWhiteSpace(text),
            IReadOnlyList<string> list => list.Count == 0,
            _ => false,
        };
}
