using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Storage.Ownership;

namespace ExtensionConfigUi.Api.Results;

/// <summary>A variable of the config that belongs to another extension.</summary>
public sealed class ConfigConflict
{
    internal ConfigConflict(string variable, string? storedAuthor, string newAuthor)
    {
        Variable = variable;
        StoredAuthor = storedAuthor;
        NewAuthor = newAuthor;
    }

    /// <summary>The name of the global variable.</summary>
    public string Variable { get; }

    /// <summary>
    /// The owner in the variable (<c>author.config</c>), or <c>null</c> if the variable holds data without an owner.
    /// </summary>
    public string? StoredAuthor { get; }

    /// <summary>The owner of this config (<c>author.config</c>).</summary>
    public string NewAuthor { get; }

    /// <summary>The variables of the report that belong to someone else, in the order values, schema.</summary>
    internal static IReadOnlyList<ConfigConflict> ListOf(OwnershipReport report) =>
        report
            .Conflicting.Select(owner => new ConfigConflict(owner.VariableName, owner.Author, report.OwnerId))
            .ToList();

    public override string ToString() => Variable + ": " + (StoredAuthor ?? "unknown owner");
}
