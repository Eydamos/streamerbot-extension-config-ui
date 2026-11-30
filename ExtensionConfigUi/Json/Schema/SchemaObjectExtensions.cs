using ExtensionConfigUi.Json.Codecs;
using ExtensionConfigUi.Text;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>
/// The ways the schema writer adds a property. Everything that is not set is left out and a flag is only written when
/// it is true, the reader knows the same defaults.
/// </summary>
internal static class SchemaObjectExtensions
{
    /// <summary>A text in several languages: an object from the language to the text, in the order of the description.</summary>
    public static void AddText(this JObject obj, string name, LocalizedText? text)
    {
        if (text is null)
        {
            return;
        }

        var texts = new JObject();
        foreach (LocalizedEntry entry in text.Entries)
        {
            texts[entry.Culture] = entry.Text;
        }

        obj[name] = texts;
    }

    public static void AddString(this JObject obj, string name, string? value)
    {
        if (value is not null)
        {
            obj[name] = value;
        }
    }

    public static void AddFlag(this JObject obj, string name, bool value)
    {
        if (value)
        {
            obj[name] = true;
        }
    }

    public static void AddValue<T>(this JObject obj, string name, T? value)
        where T : struct
    {
        if (value.HasValue)
        {
            obj[name] = JToken.FromObject(value.Value);
        }
    }

    public static void AddFormatted<T>(this JObject obj, string name, T? value, TemporalFormat<T> format)
        where T : struct
    {
        if (value.HasValue)
        {
            obj[name] = format.Format(value.Value);
        }
    }

    public static void AddRange<T>(this JObject obj, T? defaultValue, T? min, T? max, TemporalFormat<T> format)
        where T : struct
    {
        obj.AddFormatted(SchemaKeys.Default, defaultValue, format);
        obj.AddFormatted(SchemaKeys.Min, min, format);
        obj.AddFormatted(SchemaKeys.Max, max, format);
    }
}
