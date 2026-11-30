using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Text;

/// <summary>
/// A text in several languages, in the order they were added. It keeps duplicate and invalid languages on purpose, so
/// the validator can report them. Resolving the text for the Windows UI culture is not done here.
/// </summary>
internal sealed class LocalizedText
{
    private const string _english = "en";

    private readonly ReadOnlyCollection<LocalizedEntry> _entries;

    public LocalizedText(IEnumerable<KeyValuePair<string, string>> entries)
    {
        _entries = new ReadOnlyCollection<LocalizedEntry>(
            Guard.NotNull(entries, nameof(entries)).Select(CreateEntry).ToList()
        );
    }

    public static LocalizedText Empty { get; } = new(Array.Empty<KeyValuePair<string, string>>());

    public IReadOnlyList<LocalizedEntry> Entries => _entries;

    /// <summary>True if there is a text for the language <c>en</c> (in any spelling of the key).</summary>
    public bool HasEnglish => _entries.Any(entry => entry.IsCultureValid && entry.Culture == _english);

    /// <summary>True if two entries have the same language, after the spelling of the keys is normalized.</summary>
    public bool HasDuplicates =>
        _entries.Select(entry => entry.Culture).Distinct(StringComparer.Ordinal).Count() != _entries.Count;

    /// <summary>Finds the first text of a language. The spelling of <paramref name="culture"/> is normalized first.</summary>
    public bool TryGet(string culture, out string text)
    {
        string key = CultureKey.TryNormalize(culture, out string normalized) ? normalized : culture;
        foreach (LocalizedEntry entry in _entries)
        {
            if (entry.Culture == key)
            {
                text = entry.Text;
                return true;
            }
        }

        text = string.Empty;
        return false;
    }

    /// <summary>Chooses the text for a UI culture, see <see cref="Resolve(string)"/>.</summary>
    public string Resolve(CultureInfo culture) => Resolve(Guard.NotNull(culture, nameof(culture)).Name);

    /// <summary>
    /// Chooses the text for a culture name such as <c>de-CH</c>. The order is: the exact culture, the language alone
    /// (<c>de</c>), another region of the same language (<c>de-DE</c>, the first one in the order of the entries) and
    /// <c>en</c>. Without <c>en</c> (a validated text always has it) the first entry counts, without entries the result
    /// is an empty string. Entries with an invalid language key are ignored. Upper and lower case do not matter, and
    /// <c>_</c> counts like <c>-</c>.
    /// </summary>
    public string Resolve(string cultureName)
    {
        string name = (cultureName ?? string.Empty).Trim().Replace('_', '-');
        if (name.Length > 0)
        {
            int dash = name.IndexOf('-');
            string language = dash < 0 ? name : name.Substring(0, dash);
            string? text = Find(entry => string.Equals(entry.Culture, name, StringComparison.OrdinalIgnoreCase))
                ?? Find(entry => string.Equals(entry.Culture, language, StringComparison.OrdinalIgnoreCase))
                ?? Find(entry =>
                    string.Equals(LanguageOf(entry.Culture), language, StringComparison.OrdinalIgnoreCase)
                );
            if (text is not null)
            {
                return text;
            }
        }

        return Find(entry => entry.Culture == _english) ?? Find(_ => true) ?? string.Empty;
    }

    private string? Find(Func<LocalizedEntry, bool> match)
    {
        foreach (LocalizedEntry entry in _entries)
        {
            if (entry.IsCultureValid && match(entry))
            {
                return entry.Text;
            }
        }

        return null;
    }

    private static string LanguageOf(string culture)
    {
        int dash = culture.IndexOf('-');
        return dash < 0 ? culture : culture.Substring(0, dash);
    }

    private static LocalizedEntry CreateEntry(KeyValuePair<string, string> pair)
    {
        bool isValid = CultureKey.TryNormalize(Guard.NotNull(pair.Key, "culture"), out string culture);
        return new LocalizedEntry(culture, Guard.NotNull(pair.Value, "text"), isValid);
    }
}
