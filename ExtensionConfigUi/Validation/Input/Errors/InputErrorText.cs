using System;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.Validation.Input.Errors;

/// <summary>Turns an <see cref="InputError"/> into the text for the user, in the language of the user.</summary>
internal static class InputErrorText
{
    public static string Of(UiLocalizer localizer, InputError error)
    {
        Guard.NotNull(localizer, nameof(localizer));
        Guard.NotNull(error, nameof(error));
        object[] args = error.Args.Select(arg => Format(arg, localizer.Culture)).ToArray();
        return localizer.Get(KeyOf(error.Code), args);
    }

    private static string KeyOf(InputErrorCode code) =>
        code switch
        {
            InputErrorCode.Required => ErrorKeys.Required,
            InputErrorCode.NotANumber => ErrorKeys.NotANumber,
            InputErrorCode.NotAWholeNumber => ErrorKeys.NotAWholeNumber,
            InputErrorCode.BelowMin => ErrorKeys.BelowMin,
            InputErrorCode.AboveMax => ErrorKeys.AboveMax,
            InputErrorCode.OutOfRange => ErrorKeys.OutOfRange,
            InputErrorCode.NotOnStep => ErrorKeys.NotOnStep,
            InputErrorCode.NotAnOption => ErrorKeys.NotAnOption,
            InputErrorCode.TooFewSelected => ErrorKeys.TooFewSelected,
            InputErrorCode.TooManySelected => ErrorKeys.TooManySelected,
            _ => throw new ArgumentOutOfRangeException(nameof(code), code, "No text for this error."),
        };

    // Numbers are formatted by the text itself. Times and dates need a short form, the default is too long for a message.
    private static object Format(object arg, CultureInfo culture) =>
        arg switch
        {
            TimeSpan time => FormatTime(time, culture),
            DateTime date => date.TimeOfDay == TimeSpan.Zero
                ? date.ToString("d", culture)
                : date.ToString("g", culture),
            _ => arg,
        };

    private static string FormatTime(TimeSpan time, CultureInfo culture) =>
        time.Days == 0 && time.Seconds == 0 ? time.ToString(@"hh\:mm", culture) : time.ToString("c", culture);
}
