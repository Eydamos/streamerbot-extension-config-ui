using System;
using System.Collections.Generic;
using System.Globalization;
using ExtensionConfigUi.Json.Codecs;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>
/// The properties of one JSON object of the schema. Every read marks the property as used, <see cref="Done"/> then
/// rejects what is left over. A fault stops with a <see cref="SchemaFormatException"/> that names the path.
/// </summary>
internal sealed class SchemaProps
{
    private readonly JObject _obj;
    private readonly bool _newerMinor;
    private readonly HashSet<string> _used = new(StringComparer.Ordinal);

    public SchemaProps(JObject obj, string path, bool newerMinor)
    {
        _obj = obj;
        Path = path;
        _newerMinor = newerMinor;
    }

    public string Path { get; }

    public static SchemaFormatException Unreadable(string path, string message) =>
        new(SchemaReadStatus.Unreadable, path + ": " + message);

    /// <summary>Marks a property as read although the caller checked it elsewhere, so <see cref="Done"/> accepts it.</summary>
    public void Accept(string name) => _used.Add(name);

    /// <summary>A key of a node or of a switch. It has to match the naming rules right away, like in the builder.</summary>
    public string RequiredKey()
    {
        string key = RequiredString(SchemaKeys.Key);
        NameRules.EnsureValidKey(key);
        return key;
    }

    public string RequiredString(string name) => Required(OptionalString(name), name);

    public string? OptionalString(string name) =>
        ReadClass(name, "a text", token => token.Type == JTokenType.String ? (string?)token : null);

    /// <summary>A flag: missing means <c>false</c>.</summary>
    public bool Flag(string name) => OptionalBool(name) ?? false;

    public bool? OptionalBool(string name) =>
        ReadStruct(name, "true or false", token => token.Type == JTokenType.Boolean ? (bool?)token : null);

    public long? OptionalLong(string name) =>
        ReadStruct<long>(name, "a whole number", token => token is JValue { Value: long value } ? value : null);

    public int? OptionalInt(string name)
    {
        long? value = OptionalLong(name);
        return value is null ? null
            : value is >= int.MinValue and <= int.MaxValue ? (int)value.Value
            : throw Wrong(name, "a smaller whole number");
    }

    public decimal? OptionalDecimal(string name) =>
        ReadStruct<decimal>(name, "a number", token =>
            token is JValue { Value: long or decimal } number
                ? Convert.ToDecimal(number.Value, CultureInfo.InvariantCulture)
                : null
        );

    /// <summary>A text such as <c>18:30:00</c> that is parsed to its value, or <c>null</c> if the property is missing.</summary>
    public T? OptionalParsed<T>(string name, TemporalFormat<T> format)
        where T : struct =>
        ReadStruct<T>(name, format.Expected, token =>
            token.Type == JTokenType.String && format.TryParse((string?)token, out T value) ? value : null
        );

    public LocalizedText RequiredText(string name) => Required(OptionalText(name), name);

    /// <summary>A text in several languages: an object from the language to the text, in the order of the file.</summary>
    public LocalizedText? OptionalText(string name) => ReadClass(name, "an object from language to text", token =>
        {
            if (token is not JObject texts)
            {
                return null;
            }

            var entries = new List<KeyValuePair<string, string>>();
            foreach (JProperty property in texts.Properties())
            {
                if (property.Value.Type != JTokenType.String)
                {
                    throw Unreadable(Path + "." + name + "." + property.Name, "must be a text.");
                }

                entries.Add(new KeyValuePair<string, string>(property.Name, (string)property.Value!));
            }

            return new LocalizedText(entries);
        });

    public JArray RequiredArray(string name) => Required(OptionalArray(name), name);

    public JArray? OptionalArray(string name) => ReadClass(name, "a list", token => token as JArray);

    public JObject? OptionalObject(string name) => ReadClass(name, "an object", token => token as JObject);

    /// <summary>Reads every item of a list. <paramref name="path"/> is the path of the list, the item gets <c>[index]</c> added.</summary>
    public static List<T> Map<T>(JArray array, string path, Func<JToken, string, T> read)
    {
        var items = new List<T>(array.Count);
        for (int index = 0; index < array.Count; index++)
        {
            items.Add(read(array[index], path + "[" + index + "]"));
        }

        return items;
    }

    /// <summary>Rejects every property that was not read. An unknown property is always a fault of the schema.</summary>
    public void Done()
    {
        foreach (JProperty property in _obj.Properties())
        {
            if (!_used.Contains(property.Name))
            {
                throw Unknown(Path + "." + property.Name, "property");
            }
        }
    }

    public SchemaFormatException Unknown(string path, string what) =>
        new(
            SchemaReadStatus.Invalid,
            path
                + ": unknown "
                + what
                + "."
                + (
                    _newerMinor
                        ? " The schema was written with a newer format version, update ExtensionConfigUi.dll."
                        : ""
                )
        );

    private T Required<T>(T? value, string name)
        where T : class => value ?? throw Unreadable(Path, "'" + name + "' is missing.");

    private T? ReadClass<T>(string name, string expected, Func<JToken, T?> convert)
        where T : class
    {
        JToken? token = Take(name);
        return token is null ? null : convert(token) ?? throw Wrong(name, expected);
    }

    private T? ReadStruct<T>(string name, string expected, Func<JToken, T?> convert)
        where T : struct
    {
        JToken? token = Take(name);
        return token is null ? null : convert(token) ?? throw Wrong(name, expected);
    }

    private JToken? Take(string name)
    {
        _used.Add(name);
        return _obj.TryGetValue(name, StringComparison.Ordinal, out JToken? token) ? token : null;
    }

    private SchemaFormatException Wrong(string name, string expected) =>
        Unreadable(Path + "." + name, "must be " + expected + ".");
}
