using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Snapshot;

/// <summary>
/// The values of a config as the reader hands them out. A field counts as empty if it has no value, or if it sits in a
/// group whose switch is off (the stored value stays in the values). A multiple choice without a selection is no empty
/// field, it is an empty array, unless its group is off.
/// </summary>
internal sealed class SnapshotValues
{
    private readonly ConfigDescription _description;
    private readonly ConfigValues _values;
    private readonly Dictionary<string, string> _switchOfField = new(StringComparer.Ordinal);

    public SnapshotValues(ConfigDescription description, ConfigValues values)
    {
        _description = Guard.NotNull(description, nameof(description));
        _values = Guard.NotNull(values, nameof(values));
        foreach (Node node in description.AllNodes())
        {
            if (node is GroupNode { Switch: { } groupSwitch } group)
            {
                foreach (FieldNode child in group.Children)
                {
                    _switchOfField[child.Key] = groupSwitch.Key;
                }
            }
        }
    }

    /// <summary>
    /// Reads a field. The type is checked first, so a wrong type is reported for an empty field too. Returns <c>false</c>
    /// and the default of <typeparamref name="T"/> for an empty field.
    /// </summary>
    /// <exception cref="ConfigKeyException">The key is no field.</exception>
    /// <exception cref="ConfigTypeException">The field cannot be read as <typeparamref name="T"/>, or the value does not fit.</exception>
    public bool TryRead<T>(string key, out T value)
    {
        FieldNode field =
            _description.FindByKey(Guard.NotNull(key, nameof(key))) as FieldNode
            ?? throw new ConfigKeyException(ReaderMessages.UnknownKey(_description.Name, key));
        ValueConverter.EnsureReadableAs<T>(field);

        object? stored = StoredValue(field);
        value = stored is null ? default! : ValueConverter.Convert<T>(field, stored);
        return stored is not null;
    }

    private object? StoredValue(FieldNode field)
    {
        if (_switchOfField.TryGetValue(field.Key, out string? switchKey) && !(bool)_values[switchKey]!)
        {
            return null;
        }

        object? stored = _values[field.Key];
        return stored is null && field is MultiChoiceFieldNode ? Array.Empty<string>() : stored;
    }
}
