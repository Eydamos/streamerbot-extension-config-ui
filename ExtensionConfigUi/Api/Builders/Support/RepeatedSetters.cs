using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Api.Builders.Support;

/// <summary>Turns setters that were called more than once into problems, so every builder reports them the same way.</summary>
internal static class RepeatedSetters
{
    /// <summary>Adds one <see cref="ProblemCode.SetTwice"/> problem for each setter that was called more than once.</summary>
    /// <param name="setters">The setters of a builder.</param>
    /// <param name="key">The key of the node, or <c>null</c> for the config itself.</param>
    /// <param name="context">Collects the problems.</param>
    public static void Report(IEnumerable<SetOnceBase> setters, string? key, BuildContext context)
    {
        foreach (SetOnceBase setter in setters)
        {
            if (setter.Count > 1)
            {
                context.Add(
                    ProblemCode.SetTwice,
                    key,
                    "'" + setter.Name + "' was set " + setter.Count + " times, it can only be set once."
                );
            }
        }
    }
}
