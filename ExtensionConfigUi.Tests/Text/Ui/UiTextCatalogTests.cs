using System;
using System.Collections.Generic;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text.Ui;

[TestFixture]
public class UiTextCatalogTests
{
    private static readonly string[] _embeddedLanguages = { "en", "de" };

    [Test]
    public void Default_HasEnglishAndGerman()
    {
        Assert.That(UiTextCatalog.Default.Languages.Keys, Is.SupersetOf(_embeddedLanguages));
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
    public void FromTexts_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => UiTextCatalog.FromTexts(null!));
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
    public void FromTexts_KeepsTheLanguagesAsTheyAre()
    {
        var languages = new List<KeyValuePair<string, IReadOnlyDictionary<string, string>>>
        {
            new("en", new Dictionary<string, string> { ["a"] = "A" }),
        };

        var catalog = UiTextCatalog.FromTexts(languages);

        Assert.That(catalog.Languages["en"]["a"], Is.EqualTo("A"));
    }
}
