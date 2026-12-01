using System;
using System.Collections.Generic;
using System.Text;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Api.Exceptions;

/// <summary>
/// Thrown when a config description is invalid. <see cref="Problems"/> lists every problem; for a problem that the
/// builder detects as soon as a method is called, it holds exactly one.
/// </summary>
public sealed class ConfigDefinitionException : ConfigException
{
    internal ConfigDefinitionException(IEnumerable<ConfigProblem> problems)
        : this(ReadOnlyLists.Copy(problems)) { }

    private ConfigDefinitionException(IReadOnlyList<ConfigProblem> problems)
        : base(BuildMessage(problems))
    {
        Problems = problems;
    }

    /// <summary>All problems, in the order they were found. Never empty.</summary>
    public IReadOnlyList<ConfigProblem> Problems { get; }

    private static string BuildMessage(IReadOnlyList<ConfigProblem> problems)
    {
        if (problems.Count == 0)
        {
            throw new ArgumentException("At least one problem is required.", nameof(problems));
        }

        var message = new StringBuilder();
        message
            .Append("Config definition is invalid (")
            .Append(problems.Count)
            .Append(problems.Count == 1 ? " problem):" : " problems):");
        foreach (ConfigProblem problem in problems)
        {
            message.Append('\n').Append("- ").Append(problem);
        }

        return message.ToString();
    }
}
