using System.Globalization;

namespace ExtensionConfigUi.Validation.Input.Parsing;

/// <summary>
/// Reads numbers that the user typed, strictly and in the culture of the user. A text that is not clearly a number is
/// invalid, so no wrong value is saved without notice: in <c>de-DE</c>, <c>0,5</c> is half and <c>0.5</c> is an error.
/// </summary>
internal static class InputParser
{
    // A whole number may have separators for thousands, such as 1.000 in de-DE. A decimal number may not: there the dot
    // of the thousands and the dot of an English decimal would look the same, and 0.5 would become 5.
    private const NumberStyles _wholeNumber = NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;
    private const NumberStyles _decimalNumber = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    /// <summary>Reads a whole number. Spaces at the start and the end are ignored.</summary>
    public static ParseResult<long> ParseInteger(string? text, CultureInfo culture)
    {
        string trimmed = (text ?? string.Empty).Trim();
        if (trimmed.Length == 0)
        {
            return ParseResult<long>.Of(null);
        }

        trimmed = ThousandsGroups.UnifySpaces(trimmed, culture.NumberFormat);
        return
            ThousandsGroups.AreValid(trimmed, culture.NumberFormat)
            && long.TryParse(trimmed, _wholeNumber, culture, out long value)
            ? ParseResult<long>.Of(value)
            : ParseResult<long>.Invalid();
    }

    /// <summary>Reads a decimal number. Spaces at the start and the end are ignored.</summary>
    public static ParseResult<decimal> ParseDecimal(string? text, CultureInfo culture)
    {
        string trimmed = (text ?? string.Empty).Trim();
        if (trimmed.Length == 0)
        {
            return ParseResult<decimal>.Of(null);
        }

        return decimal.TryParse(trimmed, _decimalNumber, culture, out decimal value)
            ? ParseResult<decimal>.Of(value)
            : ParseResult<decimal>.Invalid();
    }
}
