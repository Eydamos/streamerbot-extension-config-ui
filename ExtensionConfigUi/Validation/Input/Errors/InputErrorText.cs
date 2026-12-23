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
            InputErrorCode.MissingDate => ErrorKeys.MissingDate,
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

    // Total hours, because a duration without days is typed as hours only: 30:00 and not 1.06:00:00.
    private static string FormatTime(TimeSpan time, CultureInfo culture)
    {
        string text = string.Format(culture, "{0:00}:{1:00}", (long)time.TotalHours, time.Minutes);
        return time.Seconds == 0 ? text : text + time.ToString(@"\:ss", culture);
    }
}
