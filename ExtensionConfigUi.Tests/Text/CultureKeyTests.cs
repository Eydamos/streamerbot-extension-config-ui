using ExtensionConfigUi.Text;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text;

[TestFixture]
public class CultureKeyTests
{
    [TestCase("en", "en")]
    [TestCase("de", "de")]
    [TestCase("fil", "fil", Description = "three-letter language")]
    [TestCase("EN", "en", Description = "language is lowercased")]
    [TestCase("De", "de")]
    [TestCase("de-CH", "de-CH")]
    [TestCase("de-ch", "de-CH", Description = "region is uppercased")]
    [TestCase("DE-ch", "de-CH")]
    [TestCase("de_AT", "de-AT", Description = "underscore becomes hyphen")]
    [TestCase("de_at", "de-AT")]
    [TestCase("es-419", "es-419", Description = "three-digit region")]
    [TestCase("zh-CN", "zh-CN")]
    public void TryNormalize_ValidKey_NormalizesTheSpelling(string text, string expected)
    {
        bool valid = CultureKey.TryNormalize(text, out string normalized);

        Assert.That(valid, Is.True);
        Assert.That(normalized, Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase("e", Description = "one-letter language")]
    [TestCase("english", Description = "language too long")]
    [TestCase("1e")]
    [TestCase("e1")]
    [TestCase("en-")]
    [TestCase("-en")]
    [TestCase("en-U", Description = "one-letter region")]
    [TestCase("en-USA", Description = "three-letter region")]
    [TestCase("en-Latn", Description = "script subtags are not supported")]
    [TestCase("es-41", Description = "two-digit region")]
    [TestCase("de-12")]
    [TestCase("en-US-x", Description = "three parts")]
    [TestCase("en_us_x")]
    [TestCase("de--AT")]
    [TestCase(" en")]
    [TestCase("en ")]
    [TestCase("en US")]
    [TestCase("ä")]
    public void TryNormalize_InvalidKey_ReturnsFalseAndKeepsTheInput(string text)
    {
        bool valid = CultureKey.TryNormalize(text, out string normalized);

        Assert.That(valid, Is.False);
        Assert.That(normalized, Is.EqualTo(text));
    }

    [Test]
    public void TryNormalize_Null_ReturnsFalseAndAnEmptyString()
    {
        bool valid = CultureKey.TryNormalize(null, out string normalized);

        Assert.That(valid, Is.False);
        Assert.That(normalized, Is.Empty);
    }
}
