using System;
using System.Globalization;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Text.Ui;

/// <summary>
/// The texts of the library in one culture: buttons, messages and dialogs. A text is found by its key, in the language
/// of the culture. If the language has no text, the English text is used (see <see cref="LocalizedText.Resolve(CultureInfo)"/>).
/// It never throws: an unknown key gives <c>[key]</c>, a wrong format gives the unformatted text.
/// </summary>
internal sealed class UiLocalizer
{
    private readonly UiTextCatalog _catalog;

    public UiLocalizer(CultureInfo culture)
        : this(culture, UiTextCatalog.Default) { }

    public UiLocalizer(CultureInfo culture, UiTextCatalog catalog)
    {
        Culture = Guard.NotNull(culture, nameof(culture));
        _catalog = Guard.NotNull(catalog, nameof(catalog));
    }

    /// <summary>The culture of the texts. It also formats the numbers and dates in the arguments of <see cref="Get(string, object[])"/>.</summary>
    public CultureInfo Culture { get; }

    /// <summary>The English texts, for the log and for the messages of the results.</summary>
    public static UiLocalizer English => new(CultureInfo.GetCultureInfo("en"));

    /// <summary>The texts in the Windows UI language of the current thread.</summary>
    public static UiLocalizer ForWindowsUiCulture() => new(CultureInfo.CurrentUICulture);

    /// <summary>The text of a key as it is, without formatting.</summary>
    public string Get(string key)
    {
        LocalizedText? text = _catalog.Find(key);
        return text is null ? "[" + key + "]" : text.Resolve(Culture);
    }

    /// <summary>The text of a key with the arguments put in for <c>{0}</c>, <c>{1}</c> and so on, formatted in <see cref="Culture"/>.</summary>
    public string Get(string key, params object[] args)
    {
        string text = Get(key);
        try
        {
            return string.Format(Culture, text, args);
        }
        catch (FormatException)
        {
            return text;
        }
    }
}
