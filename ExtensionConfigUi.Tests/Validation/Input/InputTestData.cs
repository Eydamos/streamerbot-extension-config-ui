using System;
using System.Linq;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Tests.Model;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Tests.Validation.Input;

/// <summary>Fields for the tests of the input rules, with the required state as a parameter.</summary>
internal static class InputTestData
{
    public static TextFieldNode TextOf(bool required) =>
        new("text", ModelTestData.Localized("text"), null, required, null, null);

    public static IntegerFieldNode Integer(
        bool required = true,
        long? min = null,
        long? max = null,
        long? step = null
    ) => new("integer", ModelTestData.Localized("integer"), null, required, null, min, max, step, false);

    public static DecimalFieldNode Decimal(
        bool required = true,
        decimal? min = null,
        decimal? max = null,
        decimal? step = null
    ) => new("decimal", ModelTestData.Localized("decimal"), null, required, null, min, max, step, false);

    public static ChoiceFieldNode Choice(bool required, params string[] values) =>
        new(
            "choice",
            ModelTestData.Localized("choice"),
            null,
            required,
            values.Select(value => new ChoiceOption(value, ModelTestData.Localized(value))).ToList(),
            null
        );

    public static MultiChoiceFieldNode MultiChoice(bool required, int? min, int? max, params string[] values) =>
        new(
            "multi",
            ModelTestData.Localized("multi"),
            null,
            required,
            values.Select(value => new ChoiceOption(value, ModelTestData.Localized(value))).ToList(),
            null,
            min,
            max,
            false
        );

    public static TimeFieldNode Time(bool required = true, TimeSpan? min = null, TimeSpan? max = null) =>
        new("time", ModelTestData.Localized("time"), null, required, null, min, max);

    public static DateFieldNode Date(bool required = true, DateTime? min = null, DateTime? max = null) =>
        new("date", ModelTestData.Localized("date"), null, required, null, min, max);

    public static DateTimeFieldNode DateTimeField(bool required = true, DateTime? min = null, DateTime? max = null) =>
        new("datetime", ModelTestData.Localized("datetime"), null, required, null, min, max);

    public static DurationFieldNode Duration(
        bool required = true,
        TimeSpan? min = null,
        TimeSpan? max = null,
        bool allowDays = false
    ) => new("duration", ModelTestData.Localized("duration"), null, required, null, min, max, allowDays);

    /// <summary>The code of an error, or <c>null</c> if there is none. It makes the assertions short.</summary>
    public static InputErrorCode? CodeOf(InputError? error) => error?.Code;
}
