using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.Validation.Input.Rules;

/// <summary>
/// The last check before saving: all values of the form against the rules of their fields. Fields of a group that is
/// switched off are not checked, not even their required state.
/// </summary>
internal static class FormRules
{
    /// <summary>The errors of all active fields, in the order the fields are defined in.</summary>
    public static IReadOnlyList<InputError> CheckAll(ConfigDescription description, ConfigValues values)
    {
        Guard.NotNull(description, nameof(description));
        Guard.NotNull(values, nameof(values));
        var activity = new FieldActivity(description);
        var errors = new List<InputError>();
        foreach (FieldNode field in description.Fields())
        {
            InputError? error = activity.IsActive(field, values) ? InputRules.Check(field, values[field.Key]) : null;
            if (error is not null)
            {
                errors.Add(error);
            }
        }

        return errors;
    }
}
