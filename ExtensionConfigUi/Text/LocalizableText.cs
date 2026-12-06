using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.Text;

/// <summary>
/// A text that is not yet in a language. The code that knows the reason creates it. The reader chooses the language, for
/// example English for the log and the language of the user for a window.
/// </summary>
internal sealed class LocalizableText
{
    private readonly Func<UiLocalizer, string> _resolve;

    public LocalizableText(string key, params object[] args)
    {
        Guard.NotNull(key, nameof(key));
        Guard.NotNull(args, nameof(args));
        _resolve = localizer => localizer.Get(key, args);
    }

    private LocalizableText(Func<UiLocalizer, string> resolve) => _resolve = resolve;

    /// <summary>A text that stays as it is in every language, such as the error of the host.</summary>
    public static LocalizableText Verbatim(string text)
    {
        Guard.NotNull(text, nameof(text));
        return new LocalizableText(_ => text);
    }

    public string In(UiLocalizer localizer) => _resolve(Guard.NotNull(localizer, nameof(localizer)));
}
