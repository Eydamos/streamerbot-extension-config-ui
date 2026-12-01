using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Validation.Input.Rules;

/// <summary>The rules for a choice and a multiple choice.</summary>
internal static class ChoiceInputRules
{
    public static InputError? CheckChoice(ChoiceFieldNode field, string? value)
    {
        if (value is null || value.Length == 0)
        {
            return field.Required ? new InputError(InputErrorCode.Required, field.Key) : null;
        }

        return ChoiceOption.Has(field.Options, value) ? null : new InputError(InputErrorCode.NotAnOption, field.Key);
    }

    /// <summary>
    /// A required field needs a choice. A limit for the number of choices applies only if something is chosen: an
    /// optional field may stay empty.
    /// </summary>
    public static InputError? CheckMultiChoice(MultiChoiceFieldNode field, IReadOnlyList<string>? value)
    {
        if (value is null || value.Count == 0)
        {
            return field.Required ? new InputError(InputErrorCode.Required, field.Key) : null;
        }

        if (value.Any(item => !ChoiceOption.Has(field.Options, item)))
        {
            return new InputError(InputErrorCode.NotAnOption, field.Key);
        }

        if (value.Count < field.MinSelected)
        {
            return new InputError(InputErrorCode.TooFewSelected, field.Key, field.MinSelected.Value);
        }

        return value.Count > field.MaxSelected
            ? new InputError(InputErrorCode.TooManySelected, field.Key, field.MaxSelected.Value)
            : null;
    }
}
