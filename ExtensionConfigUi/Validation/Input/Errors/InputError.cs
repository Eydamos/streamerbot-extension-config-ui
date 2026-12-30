using System.Collections.Generic;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Validation.Input.Errors;

/// <summary>
/// An error in the input of a field: a code and the values for the text (such as the minimum). It has no text, the text
/// depends on the language, see <see cref="InputErrorText"/>.
/// </summary>
internal sealed class InputError
{
    public InputError(InputErrorCode code, string? fieldKey = null, params object[] args)
    {
        Code = code;
        FieldKey = fieldKey;
        Args = ReadOnlyLists.Copy(Guard.NotNull(args, nameof(args)));
    }

    public InputErrorCode Code { get; }

    /// <summary>The key of the field, or <c>null</c> if the error is not tied to a field yet.</summary>
    public string? FieldKey { get; }

    /// <summary>The numbers, times and dates for the text. They are not formatted, the language of the user does that.</summary>
    public IReadOnlyList<object> Args { get; }
}
