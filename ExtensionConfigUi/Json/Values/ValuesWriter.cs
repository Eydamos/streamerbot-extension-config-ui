using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Codecs;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Values;

/// <summary>
/// Writes the values as a flat, compact JSON object: <c>$format</c>, <c>$version</c> and <c>$author</c> first, then one
/// key for every field of the description in definition order. Keys of older descriptions are not written, so they are
/// dropped when the values are saved. Texts are trimmed and an empty text is written as <c>null</c>.
/// </summary>
internal static class ValuesWriter
{
    public static string Write(ConfigValues values)
    {
        ConfigDescription description = Guard.NotNull(values, nameof(values)).Description;
        var obj = new JObject
        {
            [JsonMeta.FormatKey] = FormatVersion.CurrentText,
            [JsonMeta.VersionKey] = description.Version.ToString(),
            [JsonMeta.AuthorKey] = description.OwnerId,
        };
        foreach (FieldNode field in description.Fields())
        {
            obj[field.Key] = ToToken(field, values[field.Key]);
        }

        return obj.ToString(Formatting.None);
    }

    private static JToken ToToken(FieldNode field, object? value) =>
        value is null ? JValue.CreateNull() : FieldCodec.For(field).ToToken(field, value);
}
