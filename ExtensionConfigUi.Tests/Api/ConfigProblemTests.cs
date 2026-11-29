using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Validation;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api;

[TestFixture]
public class ConfigProblemTests
{
    [Test]
    public void Constructor_StoresCodeKeyAndMessage()
    {
        var problem = new ConfigProblem(ProblemCode.KeyInvalid, "volume", "The key is invalid.");

        Assert.That(problem.Code, Is.EqualTo(ProblemCode.KeyInvalid));
        Assert.That(problem.Key, Is.EqualTo("volume"));
        Assert.That(problem.Message, Is.EqualTo("The key is invalid."));
    }

    [Test]
    public void Constructor_AllowsNoKeyForProblemsOfTheConfigItself()
    {
        var problem = new ConfigProblem(ProblemCode.NameInvalid, null, "The name is invalid.");

        Assert.That(problem.Key, Is.Null);
    }

    [Test]
    public void Constructor_WithNullMessage_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ConfigProblem(ProblemCode.KeyInvalid, "volume", null!));
    }

    [Test]
    public void ToString_WithKey_PutsTheKeyInBracketsFirst()
    {
        var problem = new ConfigProblem(ProblemCode.KeyInvalid, "volume", "The key is invalid.");

        Assert.That(problem.ToString(), Is.EqualTo("[volume] The key is invalid."));
    }

    [Test]
    public void ToString_WithoutKey_IsTheMessage()
    {
        var problem = new ConfigProblem(ProblemCode.NameInvalid, null, "The name is invalid.");

        Assert.That(problem.ToString(), Is.EqualTo("The name is invalid."));
    }
}
