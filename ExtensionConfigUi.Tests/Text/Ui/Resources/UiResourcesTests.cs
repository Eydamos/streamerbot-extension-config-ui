using System;
using System.Collections.Generic;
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
    private static readonly Regex _placeholder = new("\\{(\\d+)[^}]*\\}", RegexOptions.CultureInvariant);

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

    private static IEnumerable<string> PlaceholdersOf(string text) =>
        _placeholder
            .Matches(text)
            .Cast<Match>()
            .Select(match => match.Groups[1].Value)
            .Distinct()
            .OrderBy(value => value);

    [Test]
    public void English_IsPresent()
    {
        Assert.That(Languages.ContainsKey(_english), Is.True);
    }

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
                    Is.EqualTo(PlaceholdersOf(Languages[_english][text.Key])),
                    language.Key + ": " + text.Key
                );
            }
        }
    }

    [Test]
    public void LanguagesOtherThanGerman_MayBeIncomplete_ButTheGapsAreListed()
    {
        foreach (string culture in Languages.Keys.Where(name => name != _english && name != _german))
        {
            IEnumerable<string> missing = Languages[_english].Keys.Where(key => !Languages[culture].ContainsKey(key));

            // A gap is allowed (English is the fallback). The output names the gaps for the contributor.
            if (missing.Any())
            {
                TestContext.Out.WriteLine(culture + " lacks: " + string.Join(", ", missing));
            }
        }
    }
}
