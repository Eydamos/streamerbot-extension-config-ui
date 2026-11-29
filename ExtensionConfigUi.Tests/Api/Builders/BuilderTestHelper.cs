using System.Linq;
using ExtensionConfigUi.Api.Builders;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Validation;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api.Builders;

internal static class BuilderTestHelper
{
    public static void AssertSetTwice(BuildContext context, string key, string setterName)
    {
        Assert.That(
            context.Problems.Any(problem =>
                problem.Code == ProblemCode.SetTwice
                && problem.Key == key
                && problem.Message.Contains("'" + setterName + "'")
            ),
            Is.True,
            "Expected a SetTwice problem for '" + setterName + "' but found: " + string.Join("; ", context.Problems)
        );
    }

    public static void AssertNoProblems(BuildContext context)
    {
        Assert.That(context.Problems, Is.Empty, string.Join("; ", context.Problems));
    }
}
