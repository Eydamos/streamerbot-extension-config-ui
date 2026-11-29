using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

    private static LocalizedEntry CreateEntry(KeyValuePair<string, string> pair)
    {
        bool isValid = CultureKey.TryNormalize(Guard.NotNull(pair.Key, "culture"), out string culture);
        return new LocalizedEntry(culture, Guard.NotNull(pair.Value, "text"), isValid);
    }
}
