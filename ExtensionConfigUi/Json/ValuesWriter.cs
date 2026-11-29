using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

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
            [ValuesMeta.FormatKey] = FormatVersion.CurrentText,
            [ValuesMeta.VersionKey] = description.Version.ToString(),
            [ValuesMeta.AuthorKey] = description.OwnerId,
        };
        foreach (FieldNode field in description.Fields())
        {
            obj[field.Key] = ToToken(field, values[field.Key]);
        }

        return obj.ToString(Formatting.None);
    }

    private static JToken ToToken(FieldNode field, object? value)
    {
        if (value is null)
        {
            return JValue.CreateNull();
        }

        switch (field)
        {
            case TextFieldNode:
                string text = ((string)value).Trim();
                return text.Length == 0 ? JValue.CreateNull() : new JValue(text);
            case ChoiceFieldNode:
                return new JValue((string)value);
            case IntegerFieldNode:
                return new JValue((long)value);
            case DecimalFieldNode:
                return new JValue((decimal)value);
            case BoolFieldNode:
                return new JValue((bool)value);
            case MultiChoiceFieldNode multi:
                return ToArray(multi, (IReadOnlyList<string>)value);
            case TimeFieldNode:
                return new JValue(ValueFormat.FormatTime((TimeSpan)value));
            case DateFieldNode:
                return new JValue(ValueFormat.FormatDate((DateTime)value));
            case DateTimeFieldNode:
                return new JValue(ValueFormat.FormatDateTime((DateTime)value));
            case DurationFieldNode:
                return new JValue(ValueFormat.FormatDuration((TimeSpan)value));
            default:
                throw new InvalidOperationException("Unknown field type " + field.GetType().Name + ".");
        }
    }

    // The chosen options are written in the order of the options, whatever order the caller used.
    private static JArray ToArray(MultiChoiceFieldNode field, IReadOnlyList<string> chosen)
    {
        foreach (string value in chosen)
        {
            if (field.Options.All(option => option.Value != value))
            {
                throw new InvalidOperationException(
                    "'" + value + "' is not an option of the field '" + field.Key + "'."
                );
            }
        }

        return new JArray(field.Options.Where(option => chosen.Contains(option.Value)).Select(option => option.Value));
    }
}
