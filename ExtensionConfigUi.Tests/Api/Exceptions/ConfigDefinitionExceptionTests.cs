using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Validation;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api.Exceptions;

[TestFixture]
public class ConfigDefinitionExceptionTests
{
    private static ConfigProblem Problem(string? key, string message) => new(ProblemCode.KeyInvalid, key, message);

    [Test]
    public void IsAConfigException()
    {
        var exception = new ConfigDefinitionException(new[] { Problem("a", "Bad.") });

        Assert.That(exception, Is.InstanceOf<ConfigException>());
        Assert.That(exception, Is.InstanceOf<Exception>());
    }

    [Test]
    public void Message_WithOneProblem_UsesTheSingularHeader()
    {
        var exception = new ConfigDefinitionException(new[] { Problem("volume", "The key is invalid.") });

        Assert.That(
            exception.Message,
            Is.EqualTo("Config definition is invalid (1 problem):\n- [volume] The key is invalid.")
        );
    }

    [Test]
    public void Message_WithSeveralProblems_ListsEachOnItsOwnLine()
    {
        var exception = new ConfigDefinitionException(new[] { Problem("a", "First."), Problem(null, "Second.") });

        Assert.That(
            exception.Message,
            Is.EqualTo("Config definition is invalid (2 problems):\n- [a] First.\n- Second.")
        );
    }

    [Test]
    public void Problems_KeepTheOrderTheyWereGivenIn()
    {
        ConfigProblem first = Problem("a", "First.");
        ConfigProblem second = Problem("b", "Second.");

        var exception = new ConfigDefinitionException(new[] { first, second });

        Assert.That(exception.Problems, Is.EqualTo(new[] { first, second }));
    }

    [Test]
    public void Problems_AreCopied_SoChangingTheSourceListDoesNotChangeTheException()
    {
        var source = new List<ConfigProblem> { Problem("a", "First.") };
        var exception = new ConfigDefinitionException(source);

        source.Add(Problem("b", "Second."));

        Assert.That(exception.Problems, Has.Count.EqualTo(1));
    }

    [Test]
    public void Problems_CannotBeChangedThroughACast()
    {
        var exception = new ConfigDefinitionException(new[] { Problem("a", "First.") });

        var list = (IList<ConfigProblem>)exception.Problems;

        Assert.Throws<NotSupportedException>(() => list.Add(Problem("b", "Second.")));
    }

    [Test]
    public void Constructor_WithoutProblems_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ConfigDefinitionException(Array.Empty<ConfigProblem>()));
    }

    [Test]
    public void Constructor_WithNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ConfigDefinitionException(null!));
    }
}
