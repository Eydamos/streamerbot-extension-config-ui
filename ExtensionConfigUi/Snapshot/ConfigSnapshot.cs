using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Host;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Snapshot;

/// <summary>
/// What a reader holds: the stored values and schema, read once, and the warnings about them. It only reads. It logs
/// each warning once and throws a <see cref="ConfigException"/> if the config cannot be used at all.
/// </summary>
internal sealed class ConfigSnapshot
{
    private ConfigSnapshot(SnapshotValues values, IEnumerable<ConfigWarning> warnings)
    {
        Values = values;
        Warnings = ReadOnlyLists.Copy(warnings);
    }

    public SnapshotValues Values { get; }

    public IReadOnlyList<ConfigWarning> Warnings { get; }

    /// <param name="store">The variables of the host.</param>
    /// <param name="name">The config name, which is also the name of the values variable.</param>
    /// <param name="author">
    /// The author name of the asking extension, or <c>null</c>. Only with it the snapshot warns about variables of
    /// someone else.
    /// </param>
    /// <exception cref="ConfigDefinitionException">The name or the author breaks the naming rules.</exception>
    /// <exception cref="ConfigNotFoundException">The schema is missing.</exception>
    /// <exception cref="ConfigUnreadableException">The host failed or the stored data cannot be used.</exception>
    public static ConfigSnapshot Load(IVariableStore store, string name, string? author)
    {
        NameRules.EnsureValidConfigName(name);
        if (author is not null)
        {
            NameRules.EnsureValidAuthor(author);
        }

        string? schemaText = null;
        string? valuesText = null;
        if (
            !HostCall.TryRun(
                () =>
                {
                    schemaText = store.Get(VariableNames.Schema(name));
                    valuesText = store.Get(name);
                },
                out string error
            )
        )
        {
            throw new ConfigUnreadableException(StorageMessages.ReadingFailed(error).In(UiLocalizer.English));
        }

        ConfigDescription description = ReadSchema(name, schemaText);
        ValuesReadResult values = ValuesReader.Read(valuesText, description);
        if (values.Status == ValuesReadStatus.NewerFormat)
        {
            throw new ConfigUnreadableException(ReaderMessages.ValuesTooNew(name));
        }

        var warnings = new List<ConfigWarning>();
        if (author is not null)
        {
            warnings.AddRange(OwnerWarnings(name, author, schemaText, valuesText));
        }

        warnings.AddRange(ValueWarnings(name, description, values));
        WarningLog.WriteAll(store, warnings);
        return new ConfigSnapshot(new SnapshotValues(description, values.Values), warnings);
    }

    private static ConfigDescription ReadSchema(string name, string? schemaText)
    {
        if (string.IsNullOrWhiteSpace(schemaText))
        {
            throw new ConfigNotFoundException(ReaderMessages.NotFound(name));
        }

        SchemaReadResult schema = SchemaReader.Read(schemaText);
        return schema.Description
            ?? throw new ConfigUnreadableException(
                ReaderMessages.SchemaUnusable(name, schema.Message, schema.Status == SchemaReadStatus.NewerFormat)
            );
    }

    private static IEnumerable<ConfigWarning> OwnerWarnings(
        string name,
        string author,
        string? schemaText,
        string? valuesText
    )
    {
        string ownerId = author + "." + name;
        var owners = new OwnershipReport(
            ownerId,
            OwnershipCheck.Classify(name, valuesText, ownerId),
            OwnershipCheck.Classify(VariableNames.Schema(name), schemaText, ownerId),
            null
        );
        return OwnershipCheck.OwnerMismatches(owners);
    }

    private static IEnumerable<ConfigWarning> ValueWarnings(
        string name,
        ConfigDescription description,
        ValuesReadResult values
    )
    {
        foreach (ConfigWarning warning in values.Warnings)
        {
            yield return warning;
        }

        if (values.Status == ValuesReadStatus.Missing)
        {
            yield return new ConfigWarning(ConfigWarningCode.MissingValues, ReaderMessages.NoValues(name), null, name);
        }

        if (VersionCheck.VersionMismatch(values.Meta?.Version, description.Version) is { } mismatch)
        {
            yield return mismatch;
        }

        if (values.Status == ValuesReadStatus.Ok)
        {
            foreach (ConfigWarning warning in EmptyRequiredFields(description, values))
            {
                yield return warning;
            }
        }
    }

    /// <summary>
    /// A warning for each required field that has no value and no default. A stored empty value is already reported by
    /// the values reader, so only a field that is missing in the stored values is reported here.
    /// </summary>
    private static IEnumerable<ConfigWarning> EmptyRequiredFields(
        ConfigDescription description,
        ValuesReadResult values
    )
    {
        foreach (FieldNode field in description.Fields())
        {
            if (field.Required && values.Values[field.Key] is null && values.MissingKeys.Contains(field.Key))
            {
                yield return new ConfigWarning(
                    ConfigWarningCode.MissingValues,
                    ReaderMessages.RequiredFieldEmpty(field.Key),
                    field.Key
                );
            }
        }
    }
}
