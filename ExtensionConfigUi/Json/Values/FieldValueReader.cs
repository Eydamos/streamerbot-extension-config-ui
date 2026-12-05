using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Codecs;
using ExtensionConfigUi.Model.Fields;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Values;

/// <summary>Reads the stored value of one field and reports what is wrong with it as warnings.</summary>
internal sealed class FieldValueReader
{
    private readonly List<ConfigWarning> _warnings;

    public FieldValueReader(List<ConfigWarning> warnings)
    {
        _warnings = warnings;
    }

    /// <summary>The value of the field in the type of <see cref="ConfigValues"/>, or <c>null</c> if it is empty.</summary>
    public object? Read(FieldNode field, JObject obj)
    {
        var codec = FieldCodec.For(field);
        object? fallback = codec.DefaultOf(field);
        if (!obj.TryGetValue(field.Key, StringComparison.Ordinal, out JToken? token))
        {
            return fallback;
        }

        if (token.Type == JTokenType.Null)
        {
            return ReadEmpty(field, fallback);
        }

        FieldRead read = codec.Read(field, token, (code, message, args) => Warn(code, field.Key, message, args));
        return read.Kind switch
        {
            FieldReadKind.Value => read.Value,
            FieldReadKind.Empty => ReadEmpty(field, fallback),
            // The options are gone, a required field keeps its default, an optional one becomes empty.
            FieldReadKind.AllRemoved => field.Required ? fallback : null,
            _ => fallback,
        };
    }

    private object? ReadEmpty(FieldNode field, object? fallback)
    {
        if (!field.Required)
        {
            return null;
        }

        Warn(
            ConfigWarningCode.InvalidValue,
            field.Key,
            "The stored value is empty but the field is required. The default is used."
        );
        return fallback;
    }

    private void Warn(ConfigWarningCode code, string key, string message, params string[] args) =>
        _warnings.Add(new ConfigWarning(code, message, key, args));
}
