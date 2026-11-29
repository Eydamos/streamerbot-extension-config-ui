using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Api;

/// <summary>
/// Thrown when a config description is invalid. <see cref="Problems"/> lists every problem; for a problem that the
/// builder detects as soon as a method is called, it holds exactly one.
/// </summary>
public sealed class ConfigDefinitionException : ConfigException
{
    internal ConfigDefinitionException(IEnumerable<ConfigProblem> problems)
        : base(BuildMessage(problems, out ReadOnlyCollection<ConfigProblem> copy))
    {
        Problems = copy;
    }

    /// <summary>All problems, in the order they were found. Never empty.</summary>
    public IReadOnlyList<ConfigProblem> Problems { get; }

    private static string BuildMessage(IEnumerable<ConfigProblem> problems, out ReadOnlyCollection<ConfigProblem> copy)
    {
        copy = new ReadOnlyCollection<ConfigProblem>(Guard.NotNull(problems, nameof(problems)).ToList());
        if (copy.Count == 0)
        {
            throw new ArgumentException("At least one problem is required.", nameof(problems));
        }

        var message = new StringBuilder();
        message
            .Append("Config definition is invalid (")
            .Append(copy.Count)
            .Append(copy.Count == 1 ? " problem):" : " problems):");
        foreach (ConfigProblem problem in copy)
        {
            message.Append('\n').Append("- ").Append(problem);
        }

        return message.ToString();
    }
}
