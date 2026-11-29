using System;
using System.Collections.Generic;
using ExtensionConfigUi.Model;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

/// <summary>
/// Builds the nodes of a description from the <c>nodes</c> tree of the schema. It only builds, it does not judge the
/// rules of a description (levels of pages, empty groups, limits and so on), the validator does that afterwards. Keys
/// have to match the naming rules right away, like in the builder.
/// </summary>
internal sealed class SchemaNodeParser
{
    private readonly bool _newerMinor;

    public SchemaNodeParser(bool newerMinor)
    {
        _newerMinor = newerMinor;
    }

    public List<Node> ParseNodes(JArray array, string path)
    {
        var nodes = new List<Node>();
        for (int index = 0; index < array.Count; index++)
        {
            nodes.Add(ParseNode(array[index], path + "[" + index + "]"));
        }

        return nodes;
    }

    private Node ParseNode(JToken token, string path)
    {
        if (token is not JObject obj)
        {
            throw SchemaProps.Unreadable(path, "must be an object.");
        }

        var props = new SchemaProps(obj, path, _newerMinor);
        string key = props.RequiredString(SchemaKeys.Key);
        NameRules.EnsureValidKey(key);
        string type = props.RequiredString(SchemaKeys.Type);
        Node node = type switch
        {
            SchemaKeys.TypePage => ParsePage(props, key, path),
            SchemaKeys.TypeGroup => ParseGroup(props, key, path),
            SchemaKeys.TypeText => ParseText(props, key),
            SchemaKeys.TypeInteger => ParseInteger(props, key),
            SchemaKeys.TypeDecimal => ParseDecimal(props, key),
            SchemaKeys.TypeBool => ParseBool(props, key),
            SchemaKeys.TypeChoice => ParseChoice(props, key, path),
            SchemaKeys.TypeMultiChoice => ParseMultiChoice(props, key, path),
            SchemaKeys.TypeTime => ParseTime(props, key),
            SchemaKeys.TypeDate => ParseDate(props, key),
            SchemaKeys.TypeDateTime => ParseDateTime(props, key),
            SchemaKeys.TypeDuration => ParseDuration(props, key),
            _ => throw props.Unknown(path + "." + SchemaKeys.Type, "type '" + type + "'"),
        };
        props.Done();
        return node;
    }

    private PageNode ParsePage(SchemaProps props, string key, string path) =>
        new(
            key,
            props.RequiredText(SchemaKeys.Title),
            props.OptionalText(SchemaKeys.Subtitle),
            props.OptionalString(SchemaKeys.Icon),
            ParseNodes(props.RequiredArray(SchemaKeys.Children), path + "." + SchemaKeys.Children)
        );

    private GroupNode ParseGroup(SchemaProps props, string key, string path)
    {
        LocalizedText title = props.RequiredText(SchemaKeys.Title);
        LocalizedText? help = props.OptionalText(SchemaKeys.Help);
        bool expanded = props.Flag(SchemaKeys.Expanded);
        BoolFieldNode? groupSwitch = ParseSwitch(props, title, path);
        string childrenPath = path + "." + SchemaKeys.Children;
        var children = new List<FieldNode>();
        foreach (Node child in ParseNodes(props.RequiredArray(SchemaKeys.Children), childrenPath))
        {
            children.Add(
                child as FieldNode
                    ?? throw new SchemaFormatException(
                        SchemaReadStatus.Invalid,
                        childrenPath + ": a group can only contain fields, '" + child.Key + "' is not a field."
                    )
            );
        }

        return new GroupNode(key, title, help, expanded, groupSwitch, children);
    }

    // The switch is a bool field that has the title of its group as label, like the builder makes it.
    private BoolFieldNode? ParseSwitch(SchemaProps props, LocalizedText title, string path)
    {
        JObject? obj = props.OptionalObject(SchemaKeys.Switch);
        if (obj is null)
        {
            return null;
        }

        var switchProps = new SchemaProps(obj, path + "." + SchemaKeys.Switch, _newerMinor);
        string switchKey = switchProps.RequiredString(SchemaKeys.Key);
        NameRules.EnsureValidKey(switchKey);
        bool defaultOn = switchProps.Flag(SchemaKeys.DefaultOn);
        switchProps.Done();
        return new BoolFieldNode(switchKey, title, null, defaultOn, false);
    }

    private static TextFieldNode ParseText(SchemaProps props, string key) =>
        new(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            Required(props),
            props.OptionalString(SchemaKeys.Default),
            props.OptionalInt(SchemaKeys.Lines)
        );

    private static IntegerFieldNode ParseInteger(SchemaProps props, string key) =>
        new(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            Required(props),
            props.OptionalLong(SchemaKeys.Default),
            props.OptionalLong(SchemaKeys.Min),
            props.OptionalLong(SchemaKeys.Max),
            props.OptionalLong(SchemaKeys.Step),
            props.Flag(SchemaKeys.NoSlider)
        );

    private static DecimalFieldNode ParseDecimal(SchemaProps props, string key) =>
        new(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            Required(props),
            props.OptionalDecimal(SchemaKeys.Default),
            props.OptionalDecimal(SchemaKeys.Min),
            props.OptionalDecimal(SchemaKeys.Max),
            props.OptionalDecimal(SchemaKeys.Step),
            props.Flag(SchemaKeys.NoSlider)
        );

    private static BoolFieldNode ParseBool(SchemaProps props, string key) =>
        new(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            props.Flag(SchemaKeys.Default),
            props.Flag(SchemaKeys.AsCheckbox)
        );

    private ChoiceFieldNode ParseChoice(SchemaProps props, string key, string path) =>
        new(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            Required(props),
            ParseOptions(props, path),
            props.OptionalString(SchemaKeys.Default)
        );

    private MultiChoiceFieldNode ParseMultiChoice(SchemaProps props, string key, string path)
    {
        LocalizedText label = props.RequiredText(SchemaKeys.Label);
        LocalizedText? help = props.OptionalText(SchemaKeys.Help);
        bool required = Required(props);
        List<ChoiceOption> options = ParseOptions(props, path);
        List<string>? defaults = ParseDefaultList(props, path);
        return new MultiChoiceFieldNode(
            key,
            label,
            help,
            required,
            options,
            defaults,
            props.OptionalInt(SchemaKeys.MinSelected),
            props.OptionalInt(SchemaKeys.MaxSelected),
            props.Flag(SchemaKeys.AsList)
        );
    }

    private static List<string>? ParseDefaultList(SchemaProps props, string path)
    {
        JArray? array = props.OptionalArray(SchemaKeys.Default);
        if (array is null)
        {
            return null;
        }

        var values = new List<string>();
        for (int index = 0; index < array.Count; index++)
        {
            if (array[index].Type != JTokenType.String)
            {
                throw SchemaProps.Unreadable(path + "." + SchemaKeys.Default + "[" + index + "]", "must be a text.");
            }

            values.Add((string)array[index]!);
        }

        return values;
    }

    private List<ChoiceOption> ParseOptions(SchemaProps props, string path)
    {
        string optionsPath = path + "." + SchemaKeys.Options;
        JArray array = props.RequiredArray(SchemaKeys.Options);
        var options = new List<ChoiceOption>();
        for (int index = 0; index < array.Count; index++)
        {
            string optionPath = optionsPath + "[" + index + "]";
            if (array[index] is not JObject obj)
            {
                throw SchemaProps.Unreadable(optionPath, "must be an object.");
            }

            var optionProps = new SchemaProps(obj, optionPath, _newerMinor);
            string value = optionProps.RequiredString(SchemaKeys.Value);
            LocalizedText label = optionProps.RequiredText(SchemaKeys.Label);
            optionProps.Done();
            options.Add(new ChoiceOption(value, label));
        }

        return options;
    }

    private static TimeFieldNode ParseTime(SchemaProps props, string key)
    {
        const string expected = "a time such as 18:30:00";
        return new TimeFieldNode(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            Required(props),
            props.OptionalParsed<TimeSpan>(SchemaKeys.Default, ValueFormat.TryParseTime, expected),
            props.OptionalParsed<TimeSpan>(SchemaKeys.Min, ValueFormat.TryParseTime, expected),
            props.OptionalParsed<TimeSpan>(SchemaKeys.Max, ValueFormat.TryParseTime, expected)
        );
    }

    private static DateFieldNode ParseDate(SchemaProps props, string key)
    {
        const string expected = "a date such as 2026-12-24";
        return new DateFieldNode(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            Required(props),
            props.OptionalParsed<DateTime>(SchemaKeys.Default, ValueFormat.TryParseDate, expected),
            props.OptionalParsed<DateTime>(SchemaKeys.Min, ValueFormat.TryParseDate, expected),
            props.OptionalParsed<DateTime>(SchemaKeys.Max, ValueFormat.TryParseDate, expected)
        );
    }

    private static DateTimeFieldNode ParseDateTime(SchemaProps props, string key)
    {
        const string expected = "a date and time such as 2026-12-24T18:30:00";
        return new DateTimeFieldNode(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            Required(props),
            props.OptionalParsed<DateTime>(SchemaKeys.Default, ValueFormat.TryParseDateTime, expected),
            props.OptionalParsed<DateTime>(SchemaKeys.Min, ValueFormat.TryParseDateTime, expected),
            props.OptionalParsed<DateTime>(SchemaKeys.Max, ValueFormat.TryParseDateTime, expected)
        );
    }

    private static DurationFieldNode ParseDuration(SchemaProps props, string key)
    {
        const string expected = "a duration such as 01:30:00";
        return new DurationFieldNode(
            key,
            props.RequiredText(SchemaKeys.Label),
            props.OptionalText(SchemaKeys.Help),
            Required(props),
            props.OptionalParsed<TimeSpan>(SchemaKeys.Default, ValueFormat.TryParseDuration, expected),
            props.OptionalParsed<TimeSpan>(SchemaKeys.Min, ValueFormat.TryParseDuration, expected),
            props.OptionalParsed<TimeSpan>(SchemaKeys.Max, ValueFormat.TryParseDuration, expected),
            props.Flag(SchemaKeys.AllowDays)
        );
    }

    // A field is required unless the schema says otherwise.
    private static bool Required(SchemaProps props) => props.OptionalBool(SchemaKeys.Required) ?? true;
}
