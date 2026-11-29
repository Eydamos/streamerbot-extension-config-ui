using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

/// <summary>
/// Reads stored values for a description. It never throws and never changes a value that is readable: wrong types and
/// formats fall back to the default of the field, everything else is kept. Every deviation is a warning. Keys the
/// description does not know are ignored.
/// </summary>
internal static class ValuesReader
{
    public static ValuesReadResult Read(string? text, ConfigDescription description)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Result(ValuesReadStatus.Missing, description, null);
        }

        if (!JsonParsing.TryParseObject(text, out JObject obj, out string error))
        {
            return Unreadable(description, "The stored values are not a JSON object (" + error + ")");
        }

        FormatStatus format = FormatVersion.Check(FormatText(obj), out _);
        if (
            (format != FormatStatus.Supported && format != FormatStatus.NewerMajor)
            || !ValuesMeta.TryRead(obj, out ValuesMeta? meta)
        )
        {
            return Unreadable(description, "The stored values have no readable '" + ValuesMeta.FormatKey + "'.");
        }

        if (format == FormatStatus.NewerMajor)
        {
            return Result(ValuesReadStatus.NewerFormat, description, meta);
        }

        var warnings = new List<ConfigWarning>();
        if (meta!.Version is null)
        {
            warnings.Add(
                new ConfigWarning(
                    ConfigWarningCode.VersionUnknown,
                    "The stored values have no valid '" + ValuesMeta.VersionKey + "'."
                )
            );
        }

        var reader = new FieldValueReader(warnings);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (FieldNode field in description.Fields())
        {
            values[field.Key] = reader.Read(field, obj);
        }

        return new ValuesReadResult(ValuesReadStatus.Ok, new ConfigValues(description, values), meta, warnings);
    }

    private static string? FormatText(JObject obj)
    {
        if (!obj.TryGetValue(ValuesMeta.FormatKey, StringComparison.Ordinal, out JToken? token))
        {
            return null;
        }

        return token.Type == JTokenType.String ? (string?)token : string.Empty;
    }

    private static ValuesReadResult Unreadable(ConfigDescription description, string message) =>
        new(
            ValuesReadStatus.Unreadable,
            ConfigValues.Defaults(description),
            null,
            new[] { new ConfigWarning(ConfigWarningCode.UnreadableValues, message) }
        );

    private static ValuesReadResult Result(ValuesReadStatus status, ConfigDescription description, ValuesMeta? meta) =>
        new(status, ConfigValues.Defaults(description), meta, Array.Empty<ConfigWarning>());
}
