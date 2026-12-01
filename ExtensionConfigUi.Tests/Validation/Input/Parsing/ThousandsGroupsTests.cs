using System.Globalization;
using ExtensionConfigUi.Validation.Input.Parsing;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Validation.Input.Parsing;

[TestFixture]
public class ThousandsGroupsTests
{
    [TestCase("1000", "de-DE", true)]
    [TestCase("1.000", "de-DE", true)]
    [TestCase("999.999", "de-DE", true)]
    [TestCase("1.234.567", "de-DE", true)]
    [TestCase("-1.234", "de-DE", true)]
    [TestCase("+1.234", "de-DE", true)]
    [TestCase("1.00", "de-DE", false)]
    [TestCase("1.0000", "de-DE", false)]
    [TestCase("1234.567", "de-DE", false)]
    [TestCase(".123", "de-DE", false)]
    [TestCase("1..000", "de-DE", false)]
    [TestCase("1,234", "en-US", true)]
    [TestCase("1,23", "en-US", false)]
    public void AreValid_ChecksTheSizeOfEveryGroup(string text, string culture, bool expected)
    {
        Assert.That(
            ThousandsGroups.AreValid(text, CultureInfo.GetCultureInfo(culture).NumberFormat),
            Is.EqualTo(expected)
        );
    }

    [Test]
    public void AreValid_AcceptsTextWithoutASeparatorWhateverTheLength()
    {
        Assert.That(ThousandsGroups.AreValid("123456789", CultureInfo.InvariantCulture.NumberFormat), Is.True);
    }
}
