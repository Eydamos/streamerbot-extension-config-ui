using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage.Host;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Storage.Ownership;

/// <summary>Finds out whose content the two variables of a config hold.</summary>
internal static class OwnershipCheck
{
    /// <summary>Decides who owns the content of a variable. The <c>$author</c> is compared exactly (ordinal).</summary>
    public static VariableOwner Classify(string variableName, string? text, string ownerId)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new VariableOwner(variableName, OwnerState.Missing, null, null);
        }

        if (!JsonParsing.TryParseObject(text, out JObject obj, out _) || !JsonMeta.TryRead(obj, out JsonMeta? meta))
        {
            return new VariableOwner(variableName, OwnerState.Unknown, text, null);
        }

        OwnerState state = meta!.Author switch
        {
            null => OwnerState.Unknown,
            var author when string.Equals(author, ownerId, StringComparison.Ordinal) => OwnerState.Ours,
            _ => OwnerState.Foreign,
        };

        return new VariableOwner(variableName, state, text, meta);
    }

    /// <summary>
    /// Reads both variables of the config once and reports who owns them. It throws what the store throws, the caller
    /// catches it.
    /// </summary>
    public static OwnershipReport Inspect(IVariableStore store, ConfigDescription description)
    {
        string valuesName = description.Name;
        string schemaName = VariableNames.Schema(description.Name);
        VariableOwner values = Classify(valuesName, store.Get(valuesName), description.OwnerId);
        VariableOwner schema = Classify(schemaName, store.Get(schemaName), description.OwnerId);

        ValuesReadResult? stored = null;
        if (values.State is (OwnerState.Ours or OwnerState.Foreign) && !values.HasNewerFormat)
        {
            ValuesReadResult read = ValuesReader.Read(values.Text, description);
            stored = read.Status == ValuesReadStatus.Ok ? read : null;
        }

        return new OwnershipReport(description.OwnerId, values, schema, stored);
    }

    /// <summary>
    /// One warning for each variable that does not belong to the asking extension: foreign content or content of an
    /// unknown origin. A missing variable is no mismatch.
    /// </summary>
    public static IEnumerable<ConfigWarning> OwnerMismatches(OwnershipReport report) =>
        report.Conflicting.Select(owner => new ConfigWarning(
            ConfigWarningCode.OwnerMismatch,
            "The variable '"
                + owner.VariableName
                + "' belongs to "
                + (owner.Author is null ? "an unknown owner" : "'" + owner.Author + "'")
                + ", not to '"
                + report.OwnerId
                + "'.",
            null,
            owner.VariableName,
            owner.Author ?? string.Empty,
            report.OwnerId
        ));
}
