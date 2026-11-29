using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;
using ExtensionConfigUi.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

/// <summary>
/// Writes a description as the compact schema JSON: the metadata first, then the tree <c>nodes</c> in display order.
/// Everything that is not set is left out and a flag is only written when it is true, the reader knows the same
/// defaults. Texts are objects from the language to the text, in the order of the description.
/// </summary>
internal static class SchemaWriter
{
    public static string Write(ConfigDescription description)
    {
        Guard.NotNull(description, nameof(description));
        var obj = new JObject
        {
            [ValuesMeta.FormatKey] = FormatVersion.CurrentText,
            [ValuesMeta.VersionKey] = description.Version.ToString(),
            [ValuesMeta.AuthorKey] = description.OwnerId,
            [SchemaKeys.Name] = description.Name,
        };
        AddText(obj, SchemaKeys.Title, description.Title);
        if (description.RequiredLibrary is not null)
        {
            obj[SchemaKeys.RequiredLibrary] = description.RequiredLibrary.ToString();
        }

        obj[SchemaKeys.Nodes] = ToArray(description.Root);
        return obj.ToString(Formatting.None);
    }

    private static JArray ToArray(IEnumerable<Node> nodes)
    {
        var array = new JArray();
        foreach (Node node in nodes)
        {
            array.Add(ToObject(node));
        }

        return array;
    }

    private static JObject ToObject(Node node)
    {
        var obj = new JObject { [SchemaKeys.Key] = node.Key };
        switch (node)
        {
            case PageNode page:
                obj[SchemaKeys.Type] = SchemaKeys.TypePage;
                AddText(obj, SchemaKeys.Title, page.Title);
                AddText(obj, SchemaKeys.Subtitle, page.Subtitle);
                AddString(obj, SchemaKeys.Icon, page.Icon);
                obj[SchemaKeys.Children] = ToArray(page.Children);
                break;
            case GroupNode group:
                WriteGroup(obj, group);
                break;
            case FieldNode field:
                WriteField(obj, field);
                break;
            default:
                throw new InvalidOperationException("Unknown node type " + node.GetType().Name + ".");
        }

        return obj;
    }

    private static void WriteGroup(JObject obj, GroupNode group)
    {
        obj[SchemaKeys.Type] = SchemaKeys.TypeGroup;
        AddText(obj, SchemaKeys.Title, group.Title);
        AddText(obj, SchemaKeys.Help, group.Help);
        AddFlag(obj, SchemaKeys.Expanded, group.Expanded);
        if (group.Switch is not null)
        {
            var groupSwitch = new JObject { [SchemaKeys.Key] = group.Switch.Key };
            AddFlag(groupSwitch, SchemaKeys.DefaultOn, group.Switch.Default);
            obj[SchemaKeys.Switch] = groupSwitch;
        }

        obj[SchemaKeys.Children] = ToArray(group.Children);
    }

    private static void WriteField(JObject obj, FieldNode field)
    {
        obj[SchemaKeys.Type] = TypeName(field);
        AddText(obj, SchemaKeys.Label, field.Label);
        AddText(obj, SchemaKeys.Help, field.Help);
        if (field is not BoolFieldNode)
        {
            obj[SchemaKeys.Required] = field.Required;
        }

        switch (field)
        {
            case TextFieldNode text:
                AddString(obj, SchemaKeys.Default, text.Default);
                AddValue(obj, SchemaKeys.Lines, text.MultilineLines);
                break;
            case IntegerFieldNode integer:
                AddNumber(obj, integer.Default, integer.Min, integer.Max, integer.Step, integer.NoSlider);
                break;
            case DecimalFieldNode number:
                AddNumber(obj, number.Default, number.Min, number.Max, number.Step, number.NoSlider);
                break;
            case BoolFieldNode flag:
                AddFlag(obj, SchemaKeys.Default, flag.Default);
                AddFlag(obj, SchemaKeys.AsCheckbox, flag.AsCheckbox);
                break;
            case ChoiceFieldNode choice:
                obj[SchemaKeys.Options] = ToOptions(choice.Options);
                AddString(obj, SchemaKeys.Default, choice.Default);
                break;
            case MultiChoiceFieldNode multi:
                WriteMultiChoice(obj, multi);
                break;
            case TimeFieldNode time:
                AddRange(obj, time.Default, time.Min, time.Max, ValueFormat.FormatTime);
                break;
            case DateFieldNode date:
                AddRange(obj, date.Default, date.Min, date.Max, ValueFormat.FormatDate);
                break;
            case DateTimeFieldNode dateTime:
                AddRange(obj, dateTime.Default, dateTime.Min, dateTime.Max, ValueFormat.FormatDateTime);
                break;
            case DurationFieldNode duration:
                AddRange(obj, duration.Default, duration.Min, duration.Max, ValueFormat.FormatDuration);
                AddFlag(obj, SchemaKeys.AllowDays, duration.AllowDays);
                break;
            default:
                throw new InvalidOperationException("Unknown field type " + field.GetType().Name + ".");
        }
    }

    private static void WriteMultiChoice(JObject obj, MultiChoiceFieldNode field)
    {
        obj[SchemaKeys.Options] = ToOptions(field.Options);
        if (field.Default is not null)
        {
            // An empty array means "nothing preselected", a missing property means "no default".
            obj[SchemaKeys.Default] = new JArray(field.Default);
        }

        AddValue(obj, SchemaKeys.MinSelected, field.MinSelected);
        AddValue(obj, SchemaKeys.MaxSelected, field.MaxSelected);
        AddFlag(obj, SchemaKeys.AsList, field.AsList);
    }

    private static void AddNumber<T>(JObject obj, T? defaultValue, T? min, T? max, T? step, bool noSlider)
        where T : struct
    {
        AddValue(obj, SchemaKeys.Default, defaultValue);
        AddValue(obj, SchemaKeys.Min, min);
        AddValue(obj, SchemaKeys.Max, max);
        AddValue(obj, SchemaKeys.Step, step);
        AddFlag(obj, SchemaKeys.NoSlider, noSlider);
    }

    private static void AddRange<T>(JObject obj, T? defaultValue, T? min, T? max, Func<T, string> format)
        where T : struct
    {
        AddFormatted(obj, SchemaKeys.Default, defaultValue, format);
        AddFormatted(obj, SchemaKeys.Min, min, format);
        AddFormatted(obj, SchemaKeys.Max, max, format);
    }

    private static JArray ToOptions(IEnumerable<ChoiceOption> options)
    {
        var array = new JArray();
        foreach (ChoiceOption option in options)
        {
            var item = new JObject { [SchemaKeys.Value] = option.Value };
            AddText(item, SchemaKeys.Label, option.Label);
            array.Add(item);
        }

        return array;
    }

    private static string TypeName(FieldNode field) =>
        field switch
        {
            TextFieldNode => SchemaKeys.TypeText,
            IntegerFieldNode => SchemaKeys.TypeInteger,
            DecimalFieldNode => SchemaKeys.TypeDecimal,
            BoolFieldNode => SchemaKeys.TypeBool,
            ChoiceFieldNode => SchemaKeys.TypeChoice,
            MultiChoiceFieldNode => SchemaKeys.TypeMultiChoice,
            TimeFieldNode => SchemaKeys.TypeTime,
            DateFieldNode => SchemaKeys.TypeDate,
            DateTimeFieldNode => SchemaKeys.TypeDateTime,
            DurationFieldNode => SchemaKeys.TypeDuration,
            _ => throw new InvalidOperationException("Unknown field type " + field.GetType().Name + "."),
        };

    private static void AddText(JObject obj, string name, LocalizedText? text)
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

    private static void AddString(JObject obj, string name, string? value)
    {
        if (value is not null)
        {
            obj[name] = value;
        }
    }

    private static void AddFlag(JObject obj, string name, bool value)
    {
        if (value)
        {
            obj[name] = true;
        }
    }

    private static void AddValue<T>(JObject obj, string name, T? value)
        where T : struct
    {
        if (value.HasValue)
        {
            obj[name] = JToken.FromObject(value.Value);
        }
    }

    private static void AddFormatted<T>(JObject obj, string name, T? value, Func<T, string> format)
        where T : struct
    {
        if (value.HasValue)
        {
            obj[name] = format(value.Value);
        }
    }
}
