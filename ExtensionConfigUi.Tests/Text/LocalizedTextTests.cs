using System;
using System.Collections.Generic;
using System.Globalization;
using ExtensionConfigUi.Text;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text;

[TestFixture]
public class LocalizedTextTests
{
    private static LocalizedText Create(params string[] cultureAndTextPairs)
    {
        var entries = new List<KeyValuePair<string, string>>();
        for (int index = 0; index < cultureAndTextPairs.Length; index += 2)
        {
            entries.Add(new KeyValuePair<string, string>(cultureAndTextPairs[index], cultureAndTextPairs[index + 1]));
        }

        return new LocalizedText(entries);
    }

    [Test]
    public void Empty_HasNoEntriesAndNoEnglish()
    {
        Assert.That(LocalizedText.Empty.Entries, Is.Empty);
        Assert.That(LocalizedText.Empty.HasEnglish, Is.False);
        Assert.That(LocalizedText.Empty.HasDuplicates, Is.False);
    }

    [Test]
    public void Entries_KeepTheOrderTheyWereAddedIn()
    {
        LocalizedText text = Create("de", "Hallo", "en", "Hello", "fr", "Salut");

        Assert.That(text.Entries[0].Culture, Is.EqualTo("de"));
        Assert.That(text.Entries[1].Culture, Is.EqualTo("en"));
        Assert.That(text.Entries[2].Culture, Is.EqualTo("fr"));
        Assert.That(text.Entries[1].Text, Is.EqualTo("Hello"));
    }

    [Test]
    public void Entries_NormalizeTheSpellingOfValidCultures()
    {
        LocalizedText text = Create("DE_at", "Servus");

        Assert.That(text.Entries[0].Culture, Is.EqualTo("de-AT"));
        Assert.That(text.Entries[0].IsCultureValid, Is.True);
    }

    [Test]
    public void Entries_KeepAnInvalidCultureAsGivenAndMarkIt()
    {
        LocalizedText text = Create("english", "Hello");

        Assert.That(text.Entries[0].Culture, Is.EqualTo("english"));
        Assert.That(text.Entries[0].IsCultureValid, Is.False);
    }

    [Test]
    public void Entries_CannotBeChangedThroughACast()
    {
        LocalizedText text = Create("en", "Hello");

        var list = (IList<LocalizedEntry>)text.Entries;

        Assert.Throws<NotSupportedException>(() => list.Add(new LocalizedEntry("de", "Hallo", true)));
    }

    [Test]
    public void Constructor_CopiesTheEntries()
    {
        var source = new List<KeyValuePair<string, string>> { new("en", "Hello") };
        var text = new LocalizedText(source);

        source.Add(new KeyValuePair<string, string>("de", "Hallo"));

        Assert.That(text.Entries, Has.Count.EqualTo(1));
    }

    [Test]
    public void Constructor_WithNullEntries_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new LocalizedText(null!));
    }

    [Test]
    public void Constructor_WithNullCultureOrText_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new LocalizedText(new[] { new KeyValuePair<string, string>(null!, "x") })
        );
        Assert.Throws<ArgumentNullException>(() =>
            new LocalizedText(new[] { new KeyValuePair<string, string>("en", null!) })
        );
    }

    [TestCase("en")]
    [TestCase("EN")]
    [TestCase("En")]
    public void HasEnglish_WithEnglishInAnySpelling_IsTrue(string culture)
    {
        Assert.That(Create(culture, "Hello").HasEnglish, Is.True);
    }

    [Test]
    public void HasEnglish_WithoutEnglish_IsFalse()
    {
        Assert.That(Create("de", "Hallo", "en-US", "Hello").HasEnglish, Is.False, "en-US is not en");
    }

    [Test]
    public void HasDuplicates_WithDistinctCultures_IsFalse()
    {
        Assert.That(Create("en", "Hello", "de", "Hallo", "de-AT", "Servus").HasDuplicates, Is.False);
    }

    [Test]
    public void HasDuplicates_WithTheSameCultureTwice_IsTrue()
    {
        Assert.That(Create("de", "Hallo", "de", "Guten Tag").HasDuplicates, Is.True);
    }

    [Test]
    public void HasDuplicates_ComparesAfterNormalizingTheSpelling()
    {
        Assert.That(Create("de-AT", "Servus", "de_at", "Griass di").HasDuplicates, Is.True);
        Assert.That(Create("en", "Hello", "EN", "Hi").HasDuplicates, Is.True);
    }

    [Test]
    public void HasDuplicates_ForTheSameInvalidCultureTwice_IsTrue()
    {
        Assert.That(Create("xx_yyy", "a", "xx_yyy", "b").HasDuplicates, Is.True);
    }

    [Test]
    public void TryGet_FindsTheTextOfALanguage()
    {
        LocalizedText text = Create("en", "Hello", "de", "Hallo");

        Assert.That(text.TryGet("de", out string result), Is.True);
        Assert.That(result, Is.EqualTo("Hallo"));
    }

    [Test]
    public void TryGet_NormalizesTheSpellingOfTheRequestedCulture()
    {
        LocalizedText text = Create("de-AT", "Servus");

        Assert.That(text.TryGet("DE_at", out string result), Is.True);
        Assert.That(result, Is.EqualTo("Servus"));
    }

    [Test]
    public void TryGet_WithDuplicates_ReturnsTheFirstText()
    {
        LocalizedText text = Create("de", "erster", "de", "zweiter");

        Assert.That(text.TryGet("de", out string result), Is.True);
        Assert.That(result, Is.EqualTo("erster"));
    }

    [Test]
    public void TryGet_ForAMissingLanguage_ReturnsFalse()
    {
        LocalizedText text = Create("en", "Hello");

        Assert.That(text.TryGet("fr", out string result), Is.False);
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void TryGet_FindsAnInvalidCultureByItsRawKey()
    {
        LocalizedText text = Create("english", "Hello");

        Assert.That(text.TryGet("english", out string result), Is.True);
        Assert.That(result, Is.EqualTo("Hello"));
    }

    [TestCase("de-CH", "de-CH")]
    [TestCase("de-ch", "de-CH")]
    [TestCase("DE_CH", "de-CH")]
    [TestCase("de-AT", "de")]
    [TestCase("de", "de")]
    [TestCase("fr-FR", "en")]
    [TestCase("", "en")]
    [TestCase("zh-Hans-CN", "en")]
    public void Resolve_WithExactParentAndFallback_PicksTheBestText(string culture, string expectedCulture)
    {
        LocalizedText text = Create("en", "en", "de", "de", "de-CH", "de-CH");

        Assert.That(text.Resolve(culture), Is.EqualTo(expectedCulture));
    }

    [Test]
    public void Resolve_WithoutExactOrParent_UsesTheFirstNeighborRegion()
    {
        LocalizedText text = Create("en", "en", "de-DE", "de-DE", "de-AT", "de-AT");

        Assert.That(text.Resolve("de-CH"), Is.EqualTo("de-DE"));
        Assert.That(text.Resolve("de"), Is.EqualTo("de-DE"));
    }

    [Test]
    public void Resolve_WithLongWindowsName_UsesTheLanguage()
    {
        LocalizedText text = Create("en", "en", "zh", "zh");

        Assert.That(text.Resolve("zh-Hans-CN"), Is.EqualTo("zh"));
    }

    [Test]
    public void Resolve_PrefersTheParentOverANeighborRegion()
    {
        LocalizedText text = Create("en", "en", "de-DE", "de-DE", "de", "de");

        Assert.That(text.Resolve("de-CH"), Is.EqualTo("de"));
    }

    [Test]
    public void Resolve_WithoutEnglish_UsesTheFirstEntry()
    {
        LocalizedText text = Create("fr", "fr", "de", "de");

        Assert.That(text.Resolve("es"), Is.EqualTo("fr"));
    }

    [Test]
    public void Resolve_WithoutEntries_IsEmpty()
    {
        Assert.That(LocalizedText.Empty.Resolve("de"), Is.Empty);
    }

    [Test]
    public void Resolve_IgnoresEntriesWithInvalidCultures()
    {
        LocalizedText text = Create("e", "bad", "en", "en");

        Assert.That(text.Resolve("e"), Is.EqualTo("en"));
    }

    [Test]
    public void Resolve_WithCultureInfo_UsesItsName()
    {
        LocalizedText text = Create("en", "en", "de", "de");

        Assert.That(text.Resolve(new CultureInfo("de-CH")), Is.EqualTo("de"));
        Assert.That(text.Resolve(CultureInfo.InvariantCulture), Is.EqualTo("en"));
        Assert.Throws<ArgumentNullException>(() => text.Resolve((CultureInfo)null!));
    }

    [Test]
    public void Resolve_WithNullName_FallsBackToEnglish()
    {
        LocalizedText text = Create("en", "en", "de", "de");

        Assert.That(text.Resolve((string)null!), Is.EqualTo("en"));
    }
}
