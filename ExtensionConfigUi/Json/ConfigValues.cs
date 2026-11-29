using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

namespace ExtensionConfigUi.Json;

/// <summary>
/// The values of a config, one entry for every field of its description (also the switch of a group). An empty field
/// is <c>null</c>. The type of a value follows the field: <c>string</c> (text and choice), <c>long</c> (integer),
/// <c>decimal</c>, <c>bool</c>, <c>IReadOnlyList&lt;string&gt;</c> (multiple choice, never empty), <c>TimeSpan</c> (time and
/// duration) and <c>DateTime</c> (date and date and time, a date has no time part).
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
            _values[field.Key] = DefaultOf(field);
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

    /// <summary>The default of a field in the type of its value, or <c>null</c> if it has none.</summary>
    public static object? DefaultOf(FieldNode field) =>
        field switch
        {
            TextFieldNode text => text.Default,
            IntegerFieldNode integer => integer.Default,
            DecimalFieldNode number => number.Default,
            BoolFieldNode flag => flag.Default,
            ChoiceFieldNode choice => choice.Default,
            MultiChoiceFieldNode multi => multi.Default is { Count: > 0 } list ? ReadOnlyLists.Copy(list) : null,
            TimeFieldNode time => time.Default,
            DateFieldNode date => date.Default,
            DateTimeFieldNode dateTime => dateTime.Default,
            DurationFieldNode duration => duration.Default,
            _ => throw new ArgumentException("Unknown field type " + field.GetType().Name + ".", nameof(field)),
        };

    private static object? Normalize(FieldNode field, object? value)
    {
        if (value is null)
        {
            return field is BoolFieldNode ? throw WrongType(field, "bool", value) : null;
        }

        return field switch
        {
            TextFieldNode or ChoiceFieldNode => value is string ? value : throw WrongType(field, "string", value),
            IntegerFieldNode => value is long ? value : throw WrongType(field, "long", value),
            DecimalFieldNode => value is decimal ? value : throw WrongType(field, "decimal", value),
            BoolFieldNode => value is bool ? value : throw WrongType(field, "bool", value),
            MultiChoiceFieldNode => NormalizeList(field, value),
            TimeFieldNode or DurationFieldNode => value is TimeSpan ? value : throw WrongType(field, "TimeSpan", value),
            DateFieldNode => value is DateTime date ? date.Date : throw WrongType(field, "DateTime", value),
            DateTimeFieldNode => value is DateTime ? value : throw WrongType(field, "DateTime", value),
            _ => throw new ArgumentException("Unknown field type " + field.GetType().Name + ".", nameof(field)),
        };
    }

    private static object? NormalizeList(FieldNode field, object value)
    {
        if (value is not IReadOnlyList<string> list)
        {
            throw WrongType(field, "IReadOnlyList<string>", value);
        }

        return list.Count == 0 ? null : ReadOnlyLists.Copy(list);
    }

    private static ArgumentException WrongType(FieldNode field, string expected, object? value) =>
        new(
            "The field '"
                + field.Key
                + "' needs a value of type "
                + expected
                + " but got "
                + (value is null ? "null" : value.GetType().Name)
                + "."
        );
}
