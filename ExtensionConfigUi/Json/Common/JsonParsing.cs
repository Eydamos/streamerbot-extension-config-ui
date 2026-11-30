using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Common;

/// <summary>
/// Reads the stored JSON the same way everywhere: dates stay strings (the stored formats are plain strings), numbers
/// with a fraction become <c>decimal</c> (nothing runs through <c>double</c>), a duplicate property name is an error and
/// nothing may follow the object.
/// </summary>
internal static class JsonParsing
{
    private static readonly JsonLoadSettings _loadSettings = new()
    {
        DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error,
    };

    /// <summary>
    /// Parses a JSON object. On failure <paramref name="result"/> is an empty object and <paramref name="error"/> says
    /// why. Nothing is thrown for bad input.
    /// </summary>
    public static bool TryParseObject(string? text, out JObject result, out string error)
    {
        result = new JObject();
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            error = "The text is empty.";
            return false;
        }

        try
        {
            using var reader = new JsonTextReader(new StringReader(text))
            {
                DateParseHandling = DateParseHandling.None,
                FloatParseHandling = FloatParseHandling.Decimal,
            };
            if (!reader.Read() || reader.TokenType != JsonToken.StartObject)
            {
                error = "The JSON is not an object.";
                return false;
            }

            var parsed = JObject.Load(reader, _loadSettings);
            if (reader.Read())
            {
                error = "There is text after the JSON object.";
                return false;
            }

            result = parsed;
            return true;
        }
        catch (JsonException exception)
        {
            error = exception.Message;
            return false;
        }
    }
}
