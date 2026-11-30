using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Text;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json.Common;

[TestFixture]
public class FormatVersionTests
{
    [Test]
    public void Current_IsOnePointZeroPointZero()
    {
        Assert.That(FormatVersion.Current.ToString(), Is.EqualTo("1.0.0"));
    }

    [TestCase("1.0.0", "Supported")]
    [TestCase("1.5.2", "Supported", Description = "newer minor")]
    [TestCase("1.0.3", "Supported", Description = "newer patch")]
    [TestCase("2.0.0", "NewerMajor")]
    [TestCase("10.1.0", "NewerMajor")]
    [TestCase("0.9.0", "OlderMajor")]
    [TestCase("1", "Invalid")]
    [TestCase("v1.0.0", "Invalid")]
    [TestCase("", "Invalid")]
    [TestCase(null, "Missing")]
    public void Check_ComparesTheMajorVersion(string? text, string expected)
    {
        Assert.That(FormatVersion.Check(text, out _).ToString(), Is.EqualTo(expected));
    }

    [Test]
    public void Check_ValidText_ReturnsTheParsedVersion()
    {
        FormatVersion.Check("1.2.0", out SemanticVersion version);

        Assert.That(version.ToString(), Is.EqualTo("1.2.0"));
    }

    [Test]
    public void Check_InvalidText_ReturnsZero()
    {
        FormatVersion.Check("nope", out SemanticVersion version);

        Assert.That(version.ToString(), Is.EqualTo("0.0.0"));
    }

    [TestCase("1.0.0", false)]
    [TestCase("1.1.0", true)]
    [TestCase("1.0.1", true)]
    [TestCase("1.0.0-beta", false, Description = "a pre-release is older")]
    public void IsNewerMinor_ComparesWithTheCurrentFormat(string text, bool expected)
    {
        Assert.That(SemanticVersion.TryParse(text, out SemanticVersion version), Is.True);
        Assert.That(FormatVersion.IsNewerMinor(version), Is.EqualTo(expected));
    }

    [TestCase("{\"$format\":\"1.0.0\"}", "Supported")]
    [TestCase("{\"$format\":\"2.0.0\"}", "NewerMajor")]
    [TestCase("{\"$format\":\"nope\"}", "Invalid")]
    [TestCase("{\"$format\":5}", "Invalid", Description = "not a text")]
    [TestCase("{}", "Missing")]
    public void Check_ReadsTheFormatOfAnObject(string json, string expected)
    {
        Assert.That(FormatVersion.Check(JObject.Parse(json), out _).ToString(), Is.EqualTo(expected));
    }
}
