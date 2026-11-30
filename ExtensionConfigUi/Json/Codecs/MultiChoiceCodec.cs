using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Fields;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Codecs;

/// <summary>The chosen options as a list in the order of the options. An empty list is stored as <c>null</c>.</summary>
internal sealed class MultiChoiceCodec : FieldCodec
{
    public override object? DefaultOf(FieldNode field) =>
        ((MultiChoiceFieldNode)field).Default is { Count: > 0 } list ? ReadOnlyLists.Copy(list) : null;

    public override object? Normalize(FieldNode field, object value) =>
        value is IReadOnlyList<string> list
            ? (list.Count == 0 ? null : ReadOnlyLists.Copy(list))
            : throw WrongType(field, typeof(IReadOnlyList<string>), value);

    public override JToken ToToken(FieldNode field, object value)
    {
        var multi = (MultiChoiceFieldNode)field;
        var chosen = (IReadOnlyList<string>)value;
        foreach (string item in chosen)
        {
            if (!ChoiceOption.Has(multi.Options, item))
            {
                throw new InvalidOperationException(
                    "'" + item + "' is not an option of the field '" + field.Key + "'."
                );
            }
        }

        return new JArray(multi.Options.Where(option => chosen.Contains(option.Value)).Select(option => option.Value));
    }

    public override FieldRead Read(FieldNode field, JToken token, Action<ConfigWarningCode, string> warn)
    {
        var multi = (MultiChoiceFieldNode)field;
        if (token is not JArray array || array.Any(item => item.Type != JTokenType.String))
        {
            warn(ConfigWarningCode.InvalidValue, "Expected a list of option values. The default is used.");
            return FieldRead.Invalid;
        }

        var stored = array.Select(item => (string)item!).ToList();
        WarnAboutRemovedOptions(multi, stored, warn);
        var chosen = multi
            .Options.Select(option => option.Value)
            .Where(value => stored.Contains(value, StringComparer.Ordinal))
            .ToList();
        if (chosen.Count == 0)
        {
            return stored.Count == 0 ? FieldRead.Empty : FieldRead.AllRemoved;
        }

        int minimum = multi.MinSelected ?? (multi.Required ? 1 : 0);
        if (chosen.Count < minimum || (multi.MaxSelected.HasValue && chosen.Count > multi.MaxSelected.Value))
        {
            warn(ConfigWarningCode.ValueOutOfRange, "The number of chosen options is outside the limits of the field.");
        }

        return FieldRead.Of(chosen);
    }

    private static void WarnAboutRemovedOptions(
        MultiChoiceFieldNode field,
        List<string> stored,
        Action<ConfigWarningCode, string> warn
    )
    {
        var removed = stored
            .Distinct(StringComparer.Ordinal)
            .Where(value => !ChoiceOption.Has(field.Options, value))
            .ToList();
        if (removed.Count > 0)
        {
            warn(
                ConfigWarningCode.OptionRemoved,
                "The options "
                    + string.Join(", ", removed.Select(value => "'" + value + "'"))
                    + " no longer exist and were removed."
            );
        }
    }
}
