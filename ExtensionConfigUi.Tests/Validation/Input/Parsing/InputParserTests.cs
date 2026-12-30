using System.Globalization;
using ExtensionConfigUi.Validation.Input.Parsing;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Validation.Input.Parsing;

[TestFixture]
public class InputParserTests
{
    private static readonly CultureInfo _german = CultureInfo.GetCultureInfo("de-DE");
    private static readonly CultureInfo _english = CultureInfo.GetCultureInfo("en-US");

    [TestCase("42", "en-US", 42L)]
    [TestCase("  42  ", "en-US", 42L)]
    [TestCase("-7", "en-US", -7L)]
    [TestCase("+7", "en-US", 7L)]
    [TestCase("1,000", "en-US", 1000L)]
    [TestCase("12,345,678", "en-US", 12345678L)]
    [TestCase("1.000", "de-DE", 1000L)]
    [TestCase("-1.000", "de-DE", -1000L)]
    [TestCase("12.345.678", "de-DE", 12345678L)]
    public void ParseInteger_AcceptsWholeNumbers(string text, string culture, long expected)
    {
        ParseResult<long> result = InputParser.ParseInteger(text, CultureInfo.GetCultureInfo(culture));

        Assert.That(result.IsValid, Is.True);
        Assert.That(result.Value, Is.EqualTo(expected));
    }

    [TestCase("1.00", "de-DE")]
    [TestCase("1.0000", "de-DE")]
    [TestCase("1000.000", "de-DE")]
    [TestCase(".100", "de-DE")]
    [TestCase("1.", "de-DE")]
    [TestCase("1,00", "en-US")]
    [TestCase("1,5", "de-DE")]
    [TestCase("1.5", "en-US")]
    [TestCase("abc", "en-US")]
    [TestCase("1 2", "en-US")]
    [TestCase("9223372036854775808", "en-US")]
    public void ParseInteger_RejectsOtherText(string text, string culture)
    {
        Assert.That(InputParser.ParseInteger(text, CultureInfo.GetCultureInfo(culture)).IsValid, Is.False);
    }

    // The group separator is set here, so the tests do not depend on the culture data of Windows.
    private static CultureInfo WithGroupSeparator(string separator)
    {
        var culture = (CultureInfo)_english.Clone();
        culture.NumberFormat.NumberGroupSeparator = separator;
        return culture;
    }

    [TestCase("\u00A0", "1 000")]
    [TestCase("\u00A0", "1\u202F000")]
    [TestCase("\u202F", "1 000")]
    [TestCase("\u202F", "1\u00A0000")]
    public void ParseInteger_TreatsEverySpaceAsASpaceSeparator(string separator, string text)
    {
        Assert.That(InputParser.ParseInteger(text, WithGroupSeparator(separator)).Value, Is.EqualTo(1000L));
    }

    [TestCase("\u00A0", "1 00")]
    [TestCase("\u202F", "1\u00A000")]
    public void ParseInteger_ChecksTheGroupsWithAnySpace(string separator, string text)
    {
        Assert.That(InputParser.ParseInteger(text, WithGroupSeparator(separator)).IsValid, Is.False);
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void ParseInteger_TreatsEmptyTextAsNoValue(string? text)
    {
        ParseResult<long> result = InputParser.ParseInteger(text, _english);

        Assert.That(result.IsValid, Is.True);
        Assert.That(result.Value, Is.Null);
    }

    [TestCase("0,5", "de-DE", "0.5")]
    [TestCase("-2,25", "de-DE", "-2.25")]
    [TestCase("7", "de-DE", "7")]
    [TestCase("0.5", "en-US", "0.5")]
    [TestCase(" 3.14 ", "en-US", "3.14")]
    public void ParseDecimal_AcceptsDecimalNumbersInTheCulture(string text, string culture, string expected)
    {
        ParseResult<decimal> result = InputParser.ParseDecimal(text, CultureInfo.GetCultureInfo(culture));

        Assert.That(result.IsValid, Is.True);
        Assert.That(result.Value, Is.EqualTo(decimal.Parse(expected, CultureInfo.InvariantCulture)));
    }

    [TestCase("0.5", "de-DE")]
    [TestCase("1.000,5", "de-DE")]
    [TestCase("1,000.5", "en-US")]
    [TestCase("1,5", "en-US")]
    [TestCase("abc", "en-US")]
    [TestCase("1e3", "en-US")]
    public void ParseDecimal_RejectsTextThatCouldBeMisread(string text, string culture)
    {
        Assert.That(InputParser.ParseDecimal(text, CultureInfo.GetCultureInfo(culture)).IsValid, Is.False);
    }

    [TestCase("")]
    [TestCase(" ")]
    [TestCase(null)]
    public void ParseDecimal_TreatsEmptyTextAsNoValue(string? text)
    {
        ParseResult<decimal> result = InputParser.ParseDecimal(text, _german);

        Assert.That(result.IsValid, Is.True);
        Assert.That(result.Value, Is.Null);
    }

    [Test]
    public void ParseInteger_UsesTheCultureNotTheCultureOfTheThread()
    {
        CultureInfo before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = _german;

            Assert.That(InputParser.ParseInteger("1,000", _english).Value, Is.EqualTo(1000L));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }
}
