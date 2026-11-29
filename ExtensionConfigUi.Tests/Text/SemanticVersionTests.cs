using ExtensionConfigUi.Text;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text;

[TestFixture]
public class SemanticVersionTests
{
    [TestCase("0.0.0")]
    [TestCase("1.0.0")]
    [TestCase("1.2.3")]
    [TestCase("10.20.30")]
    [TestCase("1.2.3-beta")]
    [TestCase("1.2.3-beta.1")]
    [TestCase("1.2.3-0.alpha-1")]
    [TestCase("1.2.3+build.5")]
    [TestCase("1.2.3-rc.1+build.5")]
    public void TryParse_ValidVersion_ParsesAndKeepsTheText(string text)
    {
        bool parsed = SemanticVersion.TryParse(text, out SemanticVersion version);

        Assert.That(parsed, Is.True);
        Assert.That(version.ToString(), Is.EqualTo(text));
    }

    [TestCase(null, Description = "null")]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("1")]
    [TestCase("1.2")]
    [TestCase("v1.2.3", Description = "v prefix")]
    [TestCase("1.2.3.4", Description = "four parts")]
    [TestCase("01.2.3", Description = "leading zero")]
    [TestCase("1.02.3")]
    [TestCase("1.2.03")]
    [TestCase("1.2.3-", Description = "empty pre-release")]
    [TestCase("1.2.3-01", Description = "leading zero in numeric pre-release")]
    [TestCase("1.2.3+", Description = "empty build metadata")]
    [TestCase(" 1.2.3")]
    [TestCase("1.2.3 ")]
    [TestCase("a.b.c")]
    [TestCase("-1.2.3")]
    public void TryParse_InvalidVersion_ReturnsFalseAndZero(string? text)
    {
        bool parsed = SemanticVersion.TryParse(text, out SemanticVersion version);

        Assert.That(parsed, Is.False);
        Assert.That(version, Is.SameAs(SemanticVersion.Zero));
    }

    [Test]
    public void Zero_IsVersionZero()
    {
        Assert.That(SemanticVersion.Zero.ToString(), Is.EqualTo("0.0.0"));
    }

    // The order of the examples in the SemVer 2.0 specification, section 11.
    [Test]
    public void CompareTo_FollowsTheSpecificationPrecedence()
    {
        string[] ascending =
        {
            "1.0.0-alpha",
            "1.0.0-alpha.1",
            "1.0.0-alpha.beta",
            "1.0.0-beta",
            "1.0.0-beta.2",
            "1.0.0-beta.11",
            "1.0.0-rc.1",
            "1.0.0",
            "2.0.0",
            "2.1.0",
            "2.1.1",
        };

        for (int smaller = 0; smaller < ascending.Length; smaller++)
        {
            for (int larger = smaller + 1; larger < ascending.Length; larger++)
            {
                SemanticVersion low = Parse(ascending[smaller]);
                SemanticVersion high = Parse(ascending[larger]);

                Assert.That(low.CompareTo(high), Is.LessThan(0), ascending[smaller] + " < " + ascending[larger]);
                Assert.That(high.CompareTo(low), Is.GreaterThan(0), ascending[larger] + " > " + ascending[smaller]);
            }
        }
    }

    [Test]
    public void CompareTo_ComparesNumbersNotText()
    {
        Assert.That(Parse("1.2.0").CompareTo(Parse("1.10.0")), Is.LessThan(0));
        Assert.That(Parse("1.9.9").CompareTo(Parse("1.10.0")), Is.LessThan(0));
    }

    [Test]
    public void CompareTo_IgnoresBuildMetadata()
    {
        Assert.That(Parse("1.0.0+a").CompareTo(Parse("1.0.0+b")), Is.EqualTo(0));
        Assert.That(Parse("1.0.0").CompareTo(Parse("1.0.0+b")), Is.EqualTo(0));
    }

    [Test]
    public void CompareTo_EqualVersions_ReturnZero()
    {
        Assert.That(Parse("1.2.3").CompareTo(Parse("1.2.3")), Is.EqualTo(0));
    }

    [Test]
    public void CompareTo_Null_IsGreaterThanNull()
    {
        Assert.That(Parse("1.0.0").CompareTo(null), Is.GreaterThan(0));
    }

    private static SemanticVersion Parse(string text)
    {
        Assert.That(SemanticVersion.TryParse(text, out SemanticVersion version), Is.True, text);
        return version;
    }
}
