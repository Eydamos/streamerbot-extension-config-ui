using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Storage.Ownership;

/// <summary>What a look at the two variables of a config found: who owns them and which values are stored.</summary>
internal sealed class OwnershipReport
{
    public OwnershipReport(string ownerId, VariableOwner values, VariableOwner schema, ValuesReadResult? storedValues)
    {
        OwnerId = ownerId;
        Values = values;
        Schema = schema;
        StoredValues = storedValues;
    }

    /// <summary>The <c>$author</c> of the asking extension.</summary>
    public string OwnerId { get; }

    public VariableOwner Values { get; }

    public VariableOwner Schema { get; }

    /// <summary>
    /// The stored values, read against the description. Set only if the values variable has our format with an
    /// <c>$author</c> and a supported major version, whoever the owner is, so that the user can keep them. Otherwise
    /// <c>null</c>.
    /// </summary>
    public ValuesReadResult? StoredValues { get; }

    /// <summary>The variables that are foreign or not recognizable, the values variable first.</summary>
    public IEnumerable<VariableOwner> Conflicting => new[] { Values, Schema }.Where(owner => owner.IsConflict);

    /// <summary>The variables that belong to someone else, in the order values, schema.</summary>
    public IReadOnlyList<ConfigConflict> ToConflicts() =>
        Conflicting.Select(owner => new ConfigConflict(owner.VariableName, owner.Author, OwnerId)).ToList();

    /// <summary>True if one of the variables is foreign or not recognizable.</summary>
    public bool HasConflict => Conflicting.Any();

    /// <summary>
    /// True if the values variable has content that is not recognizable. This content is backed up before it is replaced.
    /// </summary>
    public bool ValuesUnreadable => Values.State == OwnerState.Unknown;

    /// <summary>True if one of the variables was written by a newer library with an incompatible format.</summary>
    public bool FormatTooNew => Values.HasNewerFormat || Schema.HasNewerFormat;

    /// <summary>The newest format of the variables that are too new, or <c>null</c> if <see cref="FormatTooNew"/> is false.</summary>
    public SemanticVersion? NewestFormat =>
        new[] { Values, Schema }.Where(owner => owner.HasNewerFormat).Select(owner => owner.Meta!.Format).Max();
}
