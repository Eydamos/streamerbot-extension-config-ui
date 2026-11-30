using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Validation;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Validation;

internal static class ValidatorTestHelper
{
    public static IReadOnlyList<ConfigProblem> Validate(params Node[] root) =>
        DescriptionValidator.Validate(Tests.Model.ModelTestData.Description(root));

    public static IReadOnlyList<ConfigProblem> Validate(ConfigDescription description) =>
        DescriptionValidator.Validate(description);

    public static void AssertNone(IReadOnlyList<ConfigProblem> problems)
    {
        Assert.That(problems, Is.Empty, string.Join("; ", problems));
    }

    /// <summary>There must be exactly one problem, with this code and key.</summary>
    public static void AssertOnly(IReadOnlyList<ConfigProblem> problems, ProblemCode code, string? key)
    {
        Assert.That(problems, Has.Count.EqualTo(1), string.Join("; ", problems));
        Assert.That(problems[0].Code, Is.EqualTo(code));
        Assert.That(problems[0].Key, Is.EqualTo(key));
    }

    /// <summary>The codes of all problems, in the order they were reported.</summary>
    public static List<ProblemCode> Codes(IReadOnlyList<ConfigProblem> problems) =>
        problems.Select(problem => problem.Code).ToList();
}
