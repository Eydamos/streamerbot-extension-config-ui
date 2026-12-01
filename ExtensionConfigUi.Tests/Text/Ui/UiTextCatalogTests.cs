using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text.Ui;

[TestFixture]
public class UiTextCatalogTests
{
    private static readonly string[] _embeddedLanguages = { "en", "de" };

    // The numbers of the placeholders of a text, such as {0} or {1:d}. A doubled brace is a brace, not a placeholder.
    private static readonly Regex _placeholder = new(@"\{(\d+)[^}]*\}", RegexOptions.CultureInvariant);

    private static HashSet<int> PlaceholdersOf(string text) =>
        _placeholder
            .Matches(text.Replace("{{", string.Empty).Replace("}}", string.Empty))
            .Cast<Match>()
            .Select(match => int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture))
            .ToHashSet();

    [Test]
    public void Default_HasEnglishAndGerman()
    {
        Assert.That(UiTextCatalog.Default.Languages.Keys, Is.SupersetOf(_embeddedLanguages));
    }

    [Test]
    public void Default_EveryTextFormatsWithItsPlaceholders()
    {
        // UiText returns the raw text if formatting fails, so a wrong placeholder would show up only in the window.
        var problems = new List<string>();
        foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> language in UiTextCatalog.Default.Languages)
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

    [Test]
    public void Default_EveryLanguageUsesTheSamePlaceholdersAsEnglish()
    {
        IReadOnlyDictionary<string, string> english = UiTextCatalog.Default.Languages["en"];
        var problems = new List<string>();
        foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> language in UiTextCatalog.Default.Languages)
        {
            foreach (KeyValuePair<string, string> entry in language.Value)
            {
                if (
                    english.TryGetValue(entry.Key, out string? original)
                    && !PlaceholdersOf(original).SetEquals(PlaceholdersOf(entry.Value))
                )
                {
                    problems.Add(language.Key + ": " + entry.Key);
                }
            }
        }

        Assert.That(problems, Is.Empty);
    }

    [Test]
    public void Default_IsReadOnce()
    {
        Assert.That(UiTextCatalog.Default, Is.SameAs(UiTextCatalog.Default));
    }

    [Test]
    public void Find_ReturnsTheTextInAllLanguagesThatHaveTheKey()
    {
        LocalizedText? text = UiTextCatalog.Default.Find("button.save");

        Assert.That(text, Is.Not.Null);
        Assert.That(text!.TryGet("en", out string english), Is.True);
        Assert.That(english, Is.EqualTo("Save"));
        Assert.That(text.TryGet("de", out string german), Is.True);
        Assert.That(german, Is.EqualTo("Speichern"));
    }

    [Test]
    public void Find_ReturnsNullForAnUnknownKey()
    {
        Assert.That(UiTextCatalog.Default.Find("no.such.key"), Is.Null);
    }

    [Test]
    public void Find_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => UiTextCatalog.Default.Find(null!));
    }

    [Test]
    public void Constructor_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new UiTextCatalog(null!));
    }

    [Test]
    public void FromAssembly_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => UiTextCatalog.FromAssembly(null!));
    }

    [Test]
    public void FromAssembly_IgnoresAssembliesWithoutLanguageFiles()
    {
        var catalog = UiTextCatalog.FromAssembly(typeof(NUnit.Framework.Assert).Assembly);

        Assert.That(catalog.Languages, Is.Empty);
    }

    [Test]
    public void Constructor_KeepsTheLanguagesAsTheyAre()
    {
        var languages = new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            ["en"] = new Dictionary<string, string> { ["a"] = "A" },
        };

        var catalog = new UiTextCatalog(languages);

        Assert.That(catalog.Languages["en"]["a"], Is.EqualTo("A"));
    }
}
