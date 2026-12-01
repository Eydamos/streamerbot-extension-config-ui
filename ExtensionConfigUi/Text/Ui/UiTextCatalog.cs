using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Text.Ui;

/// <summary>
/// All texts of the library in all languages. The languages are the embedded <c>Strings*.resources</c> files, found by their
/// names: <c>Strings.resources</c> is English, <c>Strings.de.resources</c> is German. A new language needs no code. The
/// catalog does not change after it is created, so several threads can read it.
/// </summary>
internal sealed class UiTextCatalog
{
    private const string _prefix = "ExtensionConfigUi.Resources.Strings";
    private const string _suffix = ".resources";
    private const string _english = "en";

    private static readonly Lazy<UiTextCatalog> _default = new(() => FromAssembly(typeof(UiTextCatalog).Assembly));

    private readonly Dictionary<string, IReadOnlyDictionary<string, string>> _languages;
    private readonly Dictionary<string, LocalizedText> _texts;

    private UiTextCatalog(Dictionary<string, IReadOnlyDictionary<string, string>> languages)
    {
        _languages = languages;
        _texts = new Dictionary<string, LocalizedText>(StringComparer.Ordinal);
        foreach (string key in languages.Values.SelectMany(texts => texts.Keys).Distinct(StringComparer.Ordinal))
        {
            IEnumerable<KeyValuePair<string, string>> entries = languages
                .Where(language => language.Value.ContainsKey(key))
                .Select(language => new KeyValuePair<string, string>(language.Key, language.Value[key]));
            _texts.Add(key, new LocalizedText(entries));
        }
    }

    /// <summary>The catalog of the embedded languages of this library. It is read once.</summary>
    public static UiTextCatalog Default => _default.Value;

    /// <summary>The texts of each language by its culture name (<c>en</c>, <c>de</c>), as they are in the files.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Languages => _languages;

    /// <summary>Creates a catalog from texts in memory. It is meant for tests.</summary>
    public static UiTextCatalog FromTexts(
        IEnumerable<KeyValuePair<string, IReadOnlyDictionary<string, string>>> languages
    )
    {
        var copy = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        foreach (
            KeyValuePair<string, IReadOnlyDictionary<string, string>> language in Guard.NotNull(
                languages,
                nameof(languages)
            )
        )
        {
            copy.Add(language.Key, language.Value);
        }

        return new UiTextCatalog(copy);
    }

    /// <summary>Reads the <c>Strings*.resources</c> files that are embedded in an assembly.</summary>
    public static UiTextCatalog FromAssembly(Assembly assembly)
    {
        Guard.NotNull(assembly, nameof(assembly));
        var languages = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        foreach (string resourceName in assembly.GetManifestResourceNames())
        {
            if (TryGetCulture(resourceName, out string culture))
            {
                using Stream stream = assembly.GetManifestResourceStream(resourceName)!;
                languages[culture] = ReadTexts(stream);
            }
        }

        return new UiTextCatalog(languages);
    }

    /// <summary>The text of a key in all languages, or <c>null</c> if no language has the key.</summary>
    public LocalizedText? Find(string key) =>
        _texts.TryGetValue(Guard.NotNull(key, nameof(key)), out LocalizedText? text) ? text : null;

    private static bool TryGetCulture(string resourceName, out string culture)
    {
        culture = string.Empty;
        if (
            !resourceName.StartsWith(_prefix, StringComparison.Ordinal)
            || !resourceName.EndsWith(_suffix, StringComparison.Ordinal)
        )
        {
            return false;
        }

        string middle = resourceName.Substring(_prefix.Length, resourceName.Length - _prefix.Length - _suffix.Length);
        if (middle.Length == 0)
        {
            culture = _english;
            return true;
        }

        if (middle[0] != '.' || middle.Length == 1)
        {
            return false;
        }

        culture = middle.Substring(1);
        return true;
    }

    private static Dictionary<string, string> ReadTexts(Stream stream)
    {
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        using var reader = new ResourceReader(stream);
        foreach (DictionaryEntry entry in reader)
        {
            if (entry.Key is string key && entry.Value is string text)
            {
                texts[key] = text;
            }
        }

        return texts;
    }
}
