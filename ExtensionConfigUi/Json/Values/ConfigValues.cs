using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Codecs;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Json.Values;

/// <summary>
/// The values of a config, one entry for every field of its description (also the switch of a group). An empty field
/// is <c>null</c>. The type of a value follows the field: <c>string</c> (text and choice), <c>long</c> (integer),
/// <c>decimal</c>, <c>bool</c>, <c>IReadOnlyList&lt;string&gt;</c> (multiple choice, never empty), <c>TimeSpan</c> (time and
/// duration) and <c>DateTime</c> (date and date and time, a date has no time part). The <c>object</c> type of a value is
/// the deliberate boundary: the type follows the field, and <see cref="FieldCodec"/> checks it when a value comes in.
/// </summary>
internal sealed class ConfigValues
{
    private readonly Dictionary<string, object?> _values = new(StringComparer.Ordinal);

    /// <summary>
    /// Creates the values. Fields that are not in <paramref name="values"/> get their default. A key that is no field or a
    /// value of the wrong type is a programming error and throws an <see cref="ArgumentException"/>.
    /// </summary>
    public ConfigValues(ConfigDescription description, IEnumerable<KeyValuePair<string, object?>> values)
    {
        Description = Guard.NotNull(description, nameof(description));
        foreach (FieldNode field in description.Fields())
        {
            _values[field.Key] = FieldCodec.For(field).DefaultOf(field);
        }

        foreach (KeyValuePair<string, object?> pair in Guard.NotNull(values, nameof(values)))
        {
            if (description.FindByKey(pair.Key) is not FieldNode field)
            {
                throw new ArgumentException("'" + pair.Key + "' is not a field of the config.", nameof(values));
            }

            _values[field.Key] = Normalize(field, pair.Value);
        }
    }

    public ConfigDescription Description { get; }

    /// <summary>The value of a field, or <c>null</c> if it is empty.</summary>
    public object? this[string key] =>
        _values.TryGetValue(Guard.NotNull(key, nameof(key)), out object? value)
            ? value
            : throw new ArgumentException("'" + key + "' is not a field of the config.", nameof(key));

    /// <summary>All values by key.</summary>
    public IReadOnlyDictionary<string, object?> All => _values;

    /// <summary>The values with every field at its default.</summary>
    public static ConfigValues Defaults(ConfigDescription description) =>
        new(description, new Dictionary<string, object?>());

    private static object? Normalize(FieldNode field, object? value)
    {
        var codec = FieldCodec.For(field);
        if (value is null)
        {
            return codec.AllowsNull
                ? null
                : throw new ArgumentException("The field '" + field.Key + "' needs a value, it cannot be empty.");
        }

        return codec.Normalize(field, value);
    }
}
