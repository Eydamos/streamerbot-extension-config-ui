using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Text;

/// <summary>
/// The naming rule for the author name, the config name and all keys: lowercase letters, digits and underscores,
/// starting with a letter, at most 64 characters. Checked with a loop instead of a regular expression, because a
/// pattern ending in <c>$</c> would accept a trailing line break.
/// </summary>
internal static class KeyPattern
{
    public const int MaxLength = 64;

    /// <summary>Returns the problem of <paramref name="value"/>, or <c>null</c> if it is a valid name.</summary>
    /// <param name="value">The name to check.</param>
    /// <param name="invalidCode">The code to report when the characters do not match the pattern.</param>
    public static ProblemCode? FindProblem(string value, ProblemCode invalidCode)
    {
        if (!MatchesPattern(value))
        {
            return invalidCode;
        }

        return value.Length > MaxLength ? ProblemCode.IdentifierTooLong : null;
    }

    private static bool MatchesPattern(string value)
    {
        if (value.Length == 0 || !IsLowercaseLetter(value[0]))
        {
            return false;
        }

        for (int index = 1; index < value.Length; index++)
        {
            char character = value[index];
            if (!IsLowercaseLetter(character) && !IsDigit(character) && character != '_')
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsLowercaseLetter(char character) => character >= 'a' && character <= 'z';

    private static bool IsDigit(char character) => character >= '0' && character <= '9';
}
