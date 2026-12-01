using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text.Ui.Resources;

/// <summary>Checks the language files: every language has valid text, German is complete and every key has a constant.</summary>
[TestFixture]
public class UiResourcesTests
{
    private const string _english = "en";
    private const string _german = "de";
    private static readonly Regex _keyPattern = new("^[a-z0-9]+([._][a-z0-9]+)*$", RegexOptions.CultureInvariant);

    private static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Languages =>
        UiTextCatalog.Default.Languages;

    private static IEnumerable<FieldInfo> KeyConstants() =>
        typeof(UiLocalizer)
            .Assembly.GetTypes()
            .Where(type => type.Namespace == "ExtensionConfigUi.Text.Ui.Keys" && type.IsAbstract && type.IsSealed)
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral);

    private static IEnumerable<string> KeyValues() =>
        KeyConstants().Select(field => (string)field.GetRawConstantValue()!);

    // The numbers of the placeholders of a text, such as {0} or {1:d}. A doubled brace is a brace, not a placeholder.
    private static readonly Regex _placeholder = new(@"\{(\d+)[^}]*\}", RegexOptions.CultureInvariant);

    private static HashSet<int> PlaceholdersOf(string text) =>
        _placeholder
            .Matches(text.Replace("{{", string.Empty).Replace("}}", string.Empty))
            .Cast<Match>()
            .Select(match => int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture))
            .ToHashSet();

    [Test]
    public void CultureOfEveryFile_IsAValidCultureName()
    {
        foreach (string culture in Languages.Keys)
        {
            Assert.That(CultureKey.TryNormalize(culture, out string normalized), Is.True, culture);
            Assert.That(normalized, Is.EqualTo(culture), "The culture name must be spelled " + normalized);
        }
    }

    [Test]
    public void EveryKey_MatchesThePattern()
    {
        foreach (string key in Languages.Values.SelectMany(texts => texts.Keys).Distinct())
        {
            Assert.That(_keyPattern.IsMatch(key), Is.True, key);
        }
    }

    [Test]
    public void NoText_IsEmpty()
    {
        foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> language in Languages)
        {
            foreach (KeyValuePair<string, string> text in language.Value)
            {
                Assert.That(text.Value.Trim(), Is.Not.Empty, language.Key + ": " + text.Key);
            }
        }
    }

    [Test]
    public void EveryConstant_HasAnEnglishText()
    {
        IEnumerable<string> missing = KeyValues().Where(key => !Languages[_english].ContainsKey(key));

        Assert.That(missing, Is.Empty, "Constants without an English text");
    }

    [Test]
    public void EveryEnglishText_HasAConstant()
    {
        var constants = new HashSet<string>(KeyValues(), StringComparer.Ordinal);

        IEnumerable<string> unused = Languages[_english].Keys.Where(key => !constants.Contains(key));

        Assert.That(unused, Is.Empty, "English texts without a constant in Text/Ui/Keys");
    }

    [Test]
    public void ConstantsAreUnique()
    {
        var values = KeyValues().ToList();

        Assert.That(values.Distinct().Count(), Is.EqualTo(values.Count));
    }

    [Test]
    public void German_HasEveryEnglishKey()
    {
        IEnumerable<string> missing = Languages[_english].Keys.Where(key => !Languages[_german].ContainsKey(key));

        Assert.That(missing, Is.Empty, "German texts that are missing");
    }

    [Test]
    public void EveryLanguage_HasOnlyKeysOfEnglish()
    {
        foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> language in Languages)
        {
            IEnumerable<string> extra = language.Value.Keys.Where(key => !Languages[_english].ContainsKey(key));

            Assert.That(extra, Is.Empty, language.Key + " has keys that English does not have");
        }
    }

    [Test]
    public void EveryLanguage_UsesTheSamePlaceholdersAsEnglish()
    {
        foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> language in Languages)
        {
            foreach (
                KeyValuePair<string, string> text in language.Value.Where(pair =>
                    Languages[_english].ContainsKey(pair.Key)
                )
            )
            {
                Assert.That(
                    PlaceholdersOf(text.Value),
                    Is.EquivalentTo(PlaceholdersOf(Languages[_english][text.Key])),
                    language.Key + ": " + text.Key
                );
            }
        }
    }

    [Test]
    public void EveryText_FormatsWithItsPlaceholders()
    {
        // UiLocalizer returns the raw text if formatting fails, so a wrong placeholder would show up only in the window.
        var problems = new List<string>();
        foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> language in Languages)
        {
            foreach (KeyValuePair<string, string> entry in language.Value)
            {
                object[] args = Enumerable.Repeat((object)"x", PlaceholdersOf(entry.Value).Count + 1).ToArray();
                try
                {
                    _ = string.Format(CultureInfo.InvariantCulture, entry.Value, args);
                }
                catch (FormatException)
                {
                    problems.Add(language.Key + ": " + entry.Key);
                }
            }
        }

        Assert.That(problems, Is.Empty);
    }
}
