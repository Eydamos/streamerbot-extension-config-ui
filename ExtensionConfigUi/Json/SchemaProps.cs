using System;
using System.Collections.Generic;
using ExtensionConfigUi.Text;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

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

    public string RequiredString(string name) =>
        OptionalString(name) ?? throw Unreadable(Path, "'" + name + "' is missing.");

    public string? OptionalString(string name)
    {
        JToken? token = Take(name);
        if (token is null)
        {
            return null;
        }

        return token.Type == JTokenType.String ? (string?)token : throw Wrong(name, "a text");
    }

    /// <summary>A flag: missing means <c>false</c>.</summary>
    public bool Flag(string name) => OptionalBool(name) ?? false;

    public bool? OptionalBool(string name)
    {
        JToken? token = Take(name);
        if (token is null)
        {
            return null;
        }

        return token.Type == JTokenType.Boolean ? (bool)token : throw Wrong(name, "true or false");
    }

    public long? OptionalLong(string name)
    {
        JToken? token = Take(name);
        if (token is null)
        {
            return null;
        }

        return token.Type == JTokenType.Integer && ((JValue)token).Value is long value
            ? value
            : throw Wrong(name, "a whole number");
    }

    public int? OptionalInt(string name)
    {
        long? value = OptionalLong(name);
        return value is null ? null
            : value is >= int.MinValue and <= int.MaxValue ? (int)value.Value
            : throw Wrong(name, "a smaller whole number");
    }

    public decimal? OptionalDecimal(string name)
    {
        JToken? token = Take(name);
        if (token is null)
        {
            return null;
        }

        object? raw = token is JValue value ? value.Value : null;
        return raw switch
        {
            long whole when token.Type == JTokenType.Integer => whole,
            decimal number => number,
            _ => throw Wrong(name, "a number"),
        };
    }

    public delegate bool TryParse<T>(string? text, out T value);

    /// <summary>A text such as <c>18:30:00</c> that is parsed to its value, or <c>null</c> if the property is missing.</summary>
    public T? OptionalParsed<T>(string name, TryParse<T> parse, string expected)
        where T : struct
    {
        string? text = OptionalString(name);
        if (text is null)
        {
            return null;
        }

        return parse(text, out T value) ? value : throw Wrong(name, expected);
    }

    public LocalizedText RequiredText(string name) =>
        OptionalText(name) ?? throw Unreadable(Path, "'" + name + "' is missing.");

    /// <summary>A text in several languages: an object from the language to the text, in the order of the file.</summary>
    public LocalizedText? OptionalText(string name)
    {
        JToken? token = Take(name);
        if (token is null)
        {
            return null;
        }

        if (token is not JObject texts)
        {
            throw Wrong(name, "an object from language to text");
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
    }

    public JArray RequiredArray(string name) =>
        OptionalArray(name) ?? throw Unreadable(Path, "'" + name + "' is missing.");

    public JArray? OptionalArray(string name)
    {
        JToken? token = Take(name);
        if (token is null)
        {
            return null;
        }

        return token as JArray ?? throw Wrong(name, "a list");
    }

    public JObject? OptionalObject(string name)
    {
        JToken? token = Take(name);
        if (token is null)
        {
            return null;
        }

        return token as JObject ?? throw Wrong(name, "an object");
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

    private JToken? Take(string name)
    {
        _used.Add(name);
        return _obj.TryGetValue(name, StringComparison.Ordinal, out JToken? token) ? token : null;
    }

    private SchemaFormatException Wrong(string name, string expected) =>
        Unreadable(Path + "." + name, "must be " + expected + ".");
}
