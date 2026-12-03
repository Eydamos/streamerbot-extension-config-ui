using System;
using System.Collections.Generic;
using System.Globalization;

namespace ExtensionConfigUi.Sandbox;

/// <summary>
/// The options of the sandbox for the manual test before a release: the language and the theme of the windows. Without an
/// option, the sandbox uses the language of Windows and the windows use the theme of Windows.
/// </summary>
internal sealed class SandboxOptions
{
    public const string CultureOption = "--culture";
    public const string ThemeOption = "--theme";

    private SandboxOptions(CultureInfo? culture, bool? dark)
    {
        Culture = culture;
        Dark = dark;
    }

    /// <summary>The language of the texts and the format of the numbers and dates, or <c>null</c> for the language of Windows.</summary>
    public CultureInfo? Culture { get; }

    /// <summary><c>true</c> for the dark theme, <c>false</c> for the light theme, <c>null</c> for the theme of Windows.</summary>
    public bool? Dark { get; }

    /// <summary>Reads the options. If an option is not known or has no correct value, the result is <c>null</c> and the error tells why.</summary>
    public static SandboxOptions? Parse(IReadOnlyList<string> args, out string? error)
    {
        CultureInfo? culture = null;
        bool? dark = null;
        error = null;
        for (int index = 0; index < args.Count; index += 2)
        {
            string option = args[index];
            if (index + 1 >= args.Count)
            {
                error = "The option " + option + " has no value.";
                return null;
            }

            string value = args[index + 1];
            switch (option)
            {
                case CultureOption:
                    culture = ParseCulture(value, out error);
                    break;
                case ThemeOption:
                    dark = ParseTheme(value, out error);
                    break;
                default:
                    error = "The option " + option + " is not known. Use " + CultureOption + " or " + ThemeOption + ".";
                    break;
            }

            if (error is not null)
            {
                return null;
            }
        }

        return new SandboxOptions(culture, dark);
    }

    private static CultureInfo? ParseCulture(string value, out string? error)
    {
        try
        {
            error = null;
            return CultureInfo.GetCultureInfo(value);
        }
        catch (CultureNotFoundException)
        {
            error = "The culture " + value + " is not known.";
            return null;
        }
    }

    private static bool? ParseTheme(string value, out string? error)
    {
        error = null;
        if (string.Equals(value, "dark", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.Equals(value, "light", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        error = "The theme " + value + " is not known. Use dark or light.";
        return null;
    }
}
