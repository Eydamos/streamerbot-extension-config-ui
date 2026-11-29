using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text;

[TestFixture]
public class KeyPatternTests
{
    [TestCase("a")]
    [TestCase("volume")]
    [TestCase("a1")]
    [TestCase("a_b")]
    [TestCase("abc_123")]
    [TestCase("trailing_")]
    public void FindProblem_ValidName_ReturnsNull(string value)
    {
        Assert.That(KeyPattern.FindProblem(value, ProblemCode.KeyInvalid), Is.Null);
    }

    [TestCase("", Description = "empty")]
    [TestCase("A", Description = "uppercase")]
    [TestCase("Volume")]
    [TestCase("1a", Description = "digit first")]
    [TestCase("_a", Description = "underscore first")]
    [TestCase("a-b", Description = "hyphen")]
    [TestCase("a b", Description = "space")]
    [TestCase(" a", Description = "leading space")]
    [TestCase("a ", Description = "trailing space")]
    [TestCase("a.b", Description = "dot")]
    [TestCase("ä", Description = "non-ASCII letter")]
    [TestCase("а", Description = "Cyrillic a")]
    [TestCase("abc\n", Description = "a regex ending in $ would accept this")]
    [TestCase("abc\r\n")]
    public void FindProblem_InvalidCharacters_ReturnsTheGivenCode(string value)
    {
        Assert.That(KeyPattern.FindProblem(value, ProblemCode.KeyInvalid), Is.EqualTo(ProblemCode.KeyInvalid));
    }

    [Test]
    public void FindProblem_ReportsTheCodeOfTheCaller()
    {
        Assert.That(KeyPattern.FindProblem("Bad", ProblemCode.AuthorInvalid), Is.EqualTo(ProblemCode.AuthorInvalid));
        Assert.That(KeyPattern.FindProblem("Bad", ProblemCode.NameInvalid), Is.EqualTo(ProblemCode.NameInvalid));
    }

    [Test]
    public void FindProblem_WithTheMaximumLength_ReturnsNull()
    {
        string value = new string('a', KeyPattern.MaxLength);

        Assert.That(KeyPattern.FindProblem(value, ProblemCode.KeyInvalid), Is.Null);
    }

    [Test]
    public void FindProblem_OneCharacterTooLong_ReturnsIdentifierTooLong()
    {
        string value = new string('a', KeyPattern.MaxLength + 1);

        Assert.That(KeyPattern.FindProblem(value, ProblemCode.KeyInvalid), Is.EqualTo(ProblemCode.IdentifierTooLong));
    }

    [Test]
    public void FindProblem_TooLongAndInvalid_ReportsTheInvalidCharactersFirst()
    {
        string value = "A" + new string('a', KeyPattern.MaxLength);

        Assert.That(KeyPattern.FindProblem(value, ProblemCode.KeyInvalid), Is.EqualTo(ProblemCode.KeyInvalid));
    }

    [Test]
    public void MaxLength_Is64()
    {
        Assert.That(KeyPattern.MaxLength, Is.EqualTo(64));
    }
}
