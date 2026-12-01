using System.Collections.Generic;
using System.Globalization;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text.Ui;

[TestFixture]
public class UiLocalizerTests
{
    private static UiTextCatalog Catalog() =>
        UiTextCatalog.FromTexts(
            new Dictionary<string, IReadOnlyDictionary<string, string>>
            {
                ["en"] = new Dictionary<string, string>
                {
                    ["hello"] = "Hello",
                    ["only.en"] = "Only English",
                    ["range"] = "Must be between {0} and {1}",
                    ["braces"] = "Use {x} like this",
                },
                ["de"] = new Dictionary<string, string>
                {
                    ["hello"] = "Hallo",
                    ["range"] = "Muss zwischen {0} und {1} liegen",
                },
                ["de-AT"] = new Dictionary<string, string> { ["hello"] = "Servus" },
            }
        );

    private static UiLocalizer For(string culture) => new(CultureInfo.GetCultureInfo(culture), Catalog());

    [TestCase("en-US", "Hello")]
    [TestCase("de-DE", "Hallo")]
    [TestCase("de-CH", "Hallo")]
    [TestCase("de-AT", "Servus")]
    [TestCase("fr-FR", "Hello")]
    public void Get_ResolvesTheLanguageOfTheCulture(string culture, string expected)
    {
        Assert.That(For(culture).Get("hello"), Is.EqualTo(expected));
    }

    [Test]
    public void Get_FallsBackToEnglishForAKeyThatTheLanguageLacks()
    {
        Assert.That(For("de-DE").Get("only.en"), Is.EqualTo("Only English"));
    }

    [Test]
    public void Get_ReturnsTheKeyInBracketsForAnUnknownKey()
    {
        Assert.That(For("de-DE").Get("does.not.exist"), Is.EqualTo("[does.not.exist]"));
    }

    [Test]
    public void Get_WithoutArguments_DoesNotFormatTheText()
    {
        Assert.That(For("en-US").Get("braces"), Is.EqualTo("Use {x} like this"));
    }

    [Test]
    public void Get_WithArguments_FormatsInTheCultureOfTheText()
    {
        Assert.That(For("de-DE").Get("range", 0.5m, 2m), Is.EqualTo("Muss zwischen 0,5 und 2 liegen"));
        Assert.That(For("en-US").Get("range", 0.5m, 2m), Is.EqualTo("Must be between 0.5 and 2"));
    }

    [Test]
    public void Get_WithTooFewArguments_ReturnsTheUnformattedText()
    {
        Assert.That(For("en-US").Get("range", 1), Is.EqualTo("Must be between {0} and {1}"));
    }

    [Test]
    public void Get_WithABrokenFormat_ReturnsTheUnformattedText()
    {
        Assert.That(For("en-US").Get("braces", 1), Is.EqualTo("Use {x} like this"));
    }

    [Test]
    public void Culture_IsTheCultureOfTheConstructor()
    {
        Assert.That(For("de-AT").Culture.Name, Is.EqualTo("de-AT"));
    }

    [Test]
    public void ForWindowsUiCulture_UsesTheCultureOfTheCurrentThread()
    {
        CultureInfo before = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de-DE");

            Assert.That(UiLocalizer.ForWindowsUiCulture().Culture.Name, Is.EqualTo("de-DE"));
        }
        finally
        {
            CultureInfo.CurrentUICulture = before;
        }
    }

    [Test]
    public void Constructor_RejectsNull()
    {
        Assert.Throws<System.ArgumentNullException>(() => _ = new UiLocalizer(null!));
        Assert.Throws<System.ArgumentNullException>(() => _ = new UiLocalizer(CultureInfo.InvariantCulture, null!));
    }

    [TestCase("en-US", "Save", "Cancel")]
    [TestCase("de-DE", "Speichern", "Abbrechen")]
    [TestCase("fr-FR", "Save", "Cancel")]
    public void Default_HasTheButtonTextsOfTheLibrary(string culture, string save, string cancel)
    {
        var localizer = new UiLocalizer(CultureInfo.GetCultureInfo(culture));

        Assert.That(localizer.Get(ButtonKeys.Save), Is.EqualTo(save));
        Assert.That(localizer.Get(ButtonKeys.Cancel), Is.EqualTo(cancel));
    }
}
