using System;
using System.Globalization;

namespace ExtensionConfigUi.Validation.Input.Parsing;

/// <summary>
/// Checks the groups of digits in a whole number that has a group separator. .NET accepts <c>1.00</c> as 100 in
/// <c>de-DE</c>, but a user who types this has made a mistake. Valid are a first group of 1 to 3 digits and then groups of
/// exactly 3 digits, such as <c>1.000</c> or <c>12.345.678</c>.
/// </summary>
internal static class ThousandsGroups
{
    private const int _groupSize = 3;

    public static bool AreValid(string text, NumberFormatInfo format)
    {
        string separator = format.NumberGroupSeparator;
        string digits = WithoutSign(text, format);
        if (separator.Length == 0 || digits.IndexOf(separator, StringComparison.Ordinal) < 0)
        {
            return true;
        }

        string[] groups = digits.Split(new[] { separator }, StringSplitOptions.None);
        for (int index = 0; index < groups.Length; index++)
        {
            bool isFirst = index == 0;
            bool lengthFits = isFirst
                ? groups[index].Length is >= 1 and <= _groupSize
                : groups[index].Length == _groupSize;
            if (!lengthFits)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// If the group separator is a space (a no-break space in most cultures), every space that a user can type or paste
    /// becomes that separator. Without this, <c>1 00</c> skips the check of the groups and .NET reads it as 100.
    /// </summary>
    public static string UnifySpaces(string text, NumberFormatInfo format)
    {
        string separator = format.NumberGroupSeparator;
        return separator.Length == 1 && char.IsWhiteSpace(separator[0])
            ? text.Replace(' ', separator[0]).Replace('\u00A0', separator[0]).Replace('\u202F', separator[0])
            : text;
    }

    private static string WithoutSign(string text, NumberFormatInfo format)
    {
        foreach (string sign in new[] { format.NegativeSign, format.PositiveSign })
        {
            if (sign.Length > 0 && text.StartsWith(sign, StringComparison.Ordinal))
            {
                return text.Substring(sign.Length);
            }
        }

        return text;
    }
}
