using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Text;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Flow.Session;

[TestFixture]
public class LibraryVersionTests
{
    private static SemanticVersion Version(string text) => LibraryVersion.Parse(text);

    [Test]
    public void Installed_IsTheVersionOfTheBuild()
    {
        Assert.That(LibraryVersion.Installed.CompareTo(SemanticVersion.Zero), Is.GreaterThan(0));
        Assert.That(LibraryVersion.Installed.ToString(), Does.Not.Contain("+"));
    }

    [TestCase("0.4.1-alpha.0.3+5f2a9c", "0.4.1-alpha.0.3")]
    [TestCase("1.2.0", "1.2.0")]
    public void Parse_DropsTheBuildMetadata(string informational, string expected)
    {
        Assert.That(Version(informational).ToString(), Is.EqualTo(expected));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("not a version")]
    [TestCase("+5f2a9c")]
    public void Parse_WithoutAValidVersion_IsZero(string? informational)
    {
        Assert.That(LibraryVersion.Parse(informational), Is.SameAs(SemanticVersion.Zero));
    }

    [TestCase("0.4.0", "1.2.0", ExpectedResult = true)]
    [TestCase("1.2.0", "1.2.0", ExpectedResult = false)]
    [TestCase("1.3.0", "1.2.0", ExpectedResult = false)]
    [TestCase("1.2.0-alpha.0.3", "1.2.0", ExpectedResult = true)]
    [TestCase("1.2.1-alpha.0.3", "1.2.0", ExpectedResult = false)]
    public bool IsTooOld_ComparesByTheRulesOfSemVer(string installed, string required) =>
        LibraryVersion.IsTooOld(Version(installed), Version(required));

    [Test]
    public void IsTooOld_WithoutARequiredVersion_IsFalse()
    {
        Assert.That(LibraryVersion.IsTooOld(SemanticVersion.Zero, null), Is.False);
    }
}
