namespace ExtensionConfigUi.Text;

/// <summary>
/// The key of a language in a localized text: <c>language[-REGION]</c>, for example <c>en</c>, <c>de</c> or <c>de-CH</c>.
/// Only the syntax is checked, not a list of known cultures, so the result never depends on the machine.
/// </summary>
internal static class CultureKey
{
    /// <summary>
    /// Checks the syntax and normalizes the spelling: <c>_</c> becomes <c>-</c>, the language is lowercase and a region
    /// of letters is uppercase. For an invalid key <paramref name="normalized"/> is the input unchanged.
    /// </summary>
    public static bool TryNormalize(string? text, out string normalized)
    {
        normalized = text ?? string.Empty;
        if (text is null)
        {
            return false;
        }

        string[] parts = text.Replace('_', '-').Split('-');
        if (parts.Length > 2 || !IsLanguage(parts[0]) || (parts.Length == 2 && !IsRegion(parts[1])))
        {
            return false;
        }

        normalized =
            parts.Length == 1
                ? parts[0].ToLowerInvariant()
                : parts[0].ToLowerInvariant() + "-" + parts[1].ToUpperInvariant();
        return true;
    }

    private static bool IsLanguage(string part) => (part.Length == 2 || part.Length == 3) && AllLetters(part);

    private static bool IsRegion(string part) =>
        (part.Length == 2 && AllLetters(part)) || (part.Length == 3 && AllDigits(part));

    private static bool AllLetters(string part)
    {
        foreach (char character in part)
        {
            bool isLetter = (character >= 'a' && character <= 'z') || (character >= 'A' && character <= 'Z');
            if (!isLetter)
            {
                return false;
            }
        }

        return true;
    }

    private static bool AllDigits(string part)
    {
        foreach (char character in part)
        {
            if (character < '0' || character > '9')
            {
                return false;
            }
        }

        return true;
    }
}
