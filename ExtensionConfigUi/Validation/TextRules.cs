using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Validation;

/// <summary>
/// The rules for every localized text (label, title, help text, subtitle, option label): the languages must be valid and
/// unique, there must be an English text, and no text may be empty.
/// </summary>
internal static class TextRules
{
    /// <summary>Checks a text that has to exist, such as a label or a title. A missing English text is a problem.</summary>
    public static void CheckRequired(LocalizedText text, string? key, string what, BuildContext context) =>
        Check(text, key, what, context);

    /// <summary>Checks a text that is optional. Nothing is checked when the author did not set it.</summary>
    public static void CheckOptional(LocalizedText? text, string? key, string what, BuildContext context)
    {
        if (text is not null)
        {
            Check(text, key, what, context);
        }
    }

    private static void Check(LocalizedText text, string? key, string what, BuildContext context)
    {
        foreach (LocalizedEntry entry in text.Entries)
        {
            if (!entry.IsCultureValid)
            {
                context.Add(
                    ProblemCode.CultureInvalid,
                    key,
                    "The language '"
                        + entry.Culture
                        + "' of the "
                        + what
                        + " is not valid. Use a language such as 'de' or a language with a region such as 'de-CH'."
                );
            }
        }

        if (text.HasDuplicates)
        {
            context.Add(
                ProblemCode.CultureDuplicate,
                key,
                "The " + what + " has more than one text for the same language."
            );
        }

        if (!text.HasEnglish)
        {
            context.Add(ProblemCode.TextEnglishMissing, key, "The " + what + " needs an English text.");
        }

        foreach (LocalizedEntry entry in text.Entries)
        {
            if (string.IsNullOrWhiteSpace(entry.Text))
            {
                context.Add(
                    ProblemCode.TextEmpty,
                    key,
                    "The " + what + " is empty for the language '" + entry.Culture + "'."
                );
            }
        }
    }
}
