using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Validation;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api;

internal static class ConfigBuilderTestHelper
{
    /// <summary>The keys must be exactly these, in this order.</summary>
    public static void AssertKeys(IEnumerable<string> actual, params string[] expected)
    {
        Assert.That(actual.ToList(), Is.EqualTo(expected.ToList()));
    }

    /// <summary>The exception must hold exactly one problem with this code and key.</summary>
    public static void AssertSingleProblem(ConfigDefinitionException exception, ProblemCode code, string? key)
    {
        Assert.That(exception.Problems, Has.Count.EqualTo(1), string.Join("; ", exception.Problems));
        Assert.That(exception.Problems[0].Code, Is.EqualTo(code));
        Assert.That(exception.Problems[0].Key, Is.EqualTo(key));
    }

    /// <summary>The exception must hold a problem with this code and key (and maybe others).</summary>
    public static void AssertHasProblem(ConfigDefinitionException exception, ProblemCode code, string? key)
    {
        Assert.That(
            exception.Problems.Any(problem => problem.Code == code && problem.Key == key),
            Is.True,
            "Expected " + code + " for " + (key ?? "(config)") + " but found: " + string.Join("; ", exception.Problems)
        );
    }
}
