using System;
using System.Collections.Generic;
using ExtensionConfigUi.Json.Codecs;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>The node kinds of the fields. The label, the help text and <c>required</c> are done by <see cref="SchemaNodeKind.Field{TField}"/>.</summary>
internal static class SchemaFieldKinds
{
    public static IEnumerable<SchemaNodeKind> All { get; } =
        new[]
        {
            SchemaNodeKind.Field<TextFieldNode>(SchemaKeys.TypeText, WriteText, ParseText),
            SchemaNodeKind.Field<IntegerFieldNode>(SchemaKeys.TypeInteger, WriteInteger, ParseInteger),
            SchemaNodeKind.Field<DecimalFieldNode>(SchemaKeys.TypeDecimal, WriteDecimal, ParseDecimal),
            SchemaNodeKind.Field<BoolFieldNode>(SchemaKeys.TypeBool, WriteBool, ParseBool, hasRequired: false),
            SchemaNodeKind.Field<ChoiceFieldNode>(SchemaKeys.TypeChoice, WriteChoice, ParseChoice),
            SchemaNodeKind.Field<MultiChoiceFieldNode>(SchemaKeys.TypeMultiChoice, WriteMultiChoice, ParseMultiChoice),
            SchemaNodeKind.Field<TimeFieldNode>(SchemaKeys.TypeTime, WriteTime, ParseTime),
            SchemaNodeKind.Field<DateFieldNode>(SchemaKeys.TypeDate, WriteDate, ParseDate),
            SchemaNodeKind.Field<DateTimeFieldNode>(SchemaKeys.TypeDateTime, WriteDateTime, ParseDateTime),
            SchemaNodeKind.Field<DurationFieldNode>(SchemaKeys.TypeDuration, WriteDuration, ParseDuration),
        };

    // Text.

    private static void WriteText(JObject obj, TextFieldNode field)
    {
        obj.AddString(SchemaKeys.Default, field.Default);
        obj.AddValue(SchemaKeys.Lines, field.MultilineLines);
    }

    private static TextFieldNode ParseText(NodeSource source, FieldHead head) =>
        new(
            source.Key,
            head.Label,
            head.Help,
            head.Required,
            source.Props.OptionalString(SchemaKeys.Default),
            source.Props.OptionalInt(SchemaKeys.Lines)
        );

    // Numbers.

    private static void WriteInteger(JObject obj, IntegerFieldNode field) =>
        WriteNumber(obj, field.Default, field.Min, field.Max, field.Step, field.NoSlider);

    private static IntegerFieldNode ParseInteger(NodeSource source, FieldHead head) =>
        new(
            source.Key,
            head.Label,
            head.Help,
            head.Required,
            source.Props.OptionalLong(SchemaKeys.Default),
            source.Props.OptionalLong(SchemaKeys.Min),
            source.Props.OptionalLong(SchemaKeys.Max),
            source.Props.OptionalLong(SchemaKeys.Step),
            source.Props.Flag(SchemaKeys.NoSlider)
        );

    private static void WriteDecimal(JObject obj, DecimalFieldNode field) =>
        WriteNumber(obj, field.Default, field.Min, field.Max, field.Step, field.NoSlider);

    private static DecimalFieldNode ParseDecimal(NodeSource source, FieldHead head) =>
        new(
            source.Key,
            head.Label,
            head.Help,
            head.Required,
            source.Props.OptionalDecimal(SchemaKeys.Default),
            source.Props.OptionalDecimal(SchemaKeys.Min),
            source.Props.OptionalDecimal(SchemaKeys.Max),
            source.Props.OptionalDecimal(SchemaKeys.Step),
            source.Props.Flag(SchemaKeys.NoSlider)
        );

    private static void WriteNumber<T>(JObject obj, T? defaultValue, T? min, T? max, T? step, bool noSlider)
        where T : struct
    {
        obj.AddValue(SchemaKeys.Default, defaultValue);
        obj.AddValue(SchemaKeys.Min, min);
        obj.AddValue(SchemaKeys.Max, max);
        obj.AddValue(SchemaKeys.Step, step);
        obj.AddFlag(SchemaKeys.NoSlider, noSlider);
    }

    // Bool.

    private static void WriteBool(JObject obj, BoolFieldNode field)
    {
        obj.AddFlag(SchemaKeys.Default, field.Default);
        obj.AddFlag(SchemaKeys.AsCheckbox, field.AsCheckbox);
    }

    private static BoolFieldNode ParseBool(NodeSource source, FieldHead head) =>
        new(
            source.Key,
            head.Label,
            head.Help,
            source.Props.Flag(SchemaKeys.Default),
            source.Props.Flag(SchemaKeys.AsCheckbox)
        );

    // Choices.

    private static void WriteChoice(JObject obj, ChoiceFieldNode field)
    {
        obj[SchemaKeys.Options] = ToOptions(field.Options);
        obj.AddString(SchemaKeys.Default, field.Default);
    }

    private static ChoiceFieldNode ParseChoice(NodeSource source, FieldHead head) =>
        new(
            source.Key,
            head.Label,
            head.Help,
            head.Required,
            ParseOptions(source),
            source.Props.OptionalString(SchemaKeys.Default)
        );

    private static void WriteMultiChoice(JObject obj, MultiChoiceFieldNode field)
    {
        obj[SchemaKeys.Options] = ToOptions(field.Options);
        if (field.Default is not null)
        {
            // An empty array means "nothing preselected", a missing property means "no default".
            obj[SchemaKeys.Default] = new JArray(field.Default);
        }

        obj.AddValue(SchemaKeys.MinSelected, field.MinSelected);
        obj.AddValue(SchemaKeys.MaxSelected, field.MaxSelected);
        obj.AddFlag(SchemaKeys.AsList, field.AsList);
    }

    private static MultiChoiceFieldNode ParseMultiChoice(NodeSource source, FieldHead head) =>
        new(
            source.Key,
            head.Label,
            head.Help,
            head.Required,
            ParseOptions(source),
            ParseDefaultList(source),
            source.Props.OptionalInt(SchemaKeys.MinSelected),
            source.Props.OptionalInt(SchemaKeys.MaxSelected),
            source.Props.Flag(SchemaKeys.AsList)
        );

    private static JArray ToOptions(IEnumerable<ChoiceOption> options)
    {
        var array = new JArray();
        foreach (ChoiceOption option in options)
        {
            var item = new JObject { [SchemaKeys.Value] = option.Value };
            item.AddText(SchemaKeys.Label, option.Label);
            array.Add(item);
        }

        return array;
    }

    private static List<ChoiceOption> ParseOptions(NodeSource source) =>
        SchemaProps.Map(
            source.Props.RequiredArray(SchemaKeys.Options),
            source.Path + "." + SchemaKeys.Options,
            (token, path) => ParseOption(source.Parser, token, path)
        );

    private static ChoiceOption ParseOption(SchemaNodeParser parser, JToken token, string path)
    {
        if (token is not JObject obj)
        {
            throw SchemaProps.Unreadable(path, "must be an object.");
        }

        var props = new SchemaProps(obj, path, parser.NewerMinor);
        string value = props.RequiredString(SchemaKeys.Value);
        LocalizedText label = props.RequiredText(SchemaKeys.Label);
        props.Done();
        return new ChoiceOption(value, label);
    }

    private static List<string>? ParseDefaultList(NodeSource source)
    {
        JArray? array = source.Props.OptionalArray(SchemaKeys.Default);
        return array is null
            ? null
            : SchemaProps.Map(array, source.Path + "." + SchemaKeys.Default, (token, path) =>
                token.Type == JTokenType.String ? (string)token! : throw SchemaProps.Unreadable(path, "must be a text.")
            );
    }

    // Dates, times and durations.

    private static void WriteTime(JObject obj, TimeFieldNode field) =>
        obj.AddRange(field.Default, field.Min, field.Max, ValueFormat.Time);

    private static TimeFieldNode ParseTime(NodeSource source, FieldHead head)
    {
        (TimeSpan? defaultValue, TimeSpan? min, TimeSpan? max) = ParseRange(source.Props, ValueFormat.Time);
        return new TimeFieldNode(source.Key, head.Label, head.Help, head.Required, defaultValue, min, max);
    }

    private static void WriteDate(JObject obj, DateFieldNode field) =>
        obj.AddRange(field.Default, field.Min, field.Max, ValueFormat.Date);

    private static DateFieldNode ParseDate(NodeSource source, FieldHead head)
    {
        (DateTime? defaultValue, DateTime? min, DateTime? max) = ParseRange(source.Props, ValueFormat.Date);
        return new DateFieldNode(source.Key, head.Label, head.Help, head.Required, defaultValue, min, max);
    }

    private static void WriteDateTime(JObject obj, DateTimeFieldNode field) =>
        obj.AddRange(field.Default, field.Min, field.Max, ValueFormat.DateAndTime);

    private static DateTimeFieldNode ParseDateTime(NodeSource source, FieldHead head)
    {
        (DateTime? defaultValue, DateTime? min, DateTime? max) = ParseRange(source.Props, ValueFormat.DateAndTime);
        return new DateTimeFieldNode(source.Key, head.Label, head.Help, head.Required, defaultValue, min, max);
    }

    private static void WriteDuration(JObject obj, DurationFieldNode field)
    {
        obj.AddRange(field.Default, field.Min, field.Max, ValueFormat.Duration);
        obj.AddFlag(SchemaKeys.AllowDays, field.AllowDays);
    }

    private static DurationFieldNode ParseDuration(NodeSource source, FieldHead head)
    {
        (TimeSpan? defaultValue, TimeSpan? min, TimeSpan? max) = ParseRange(source.Props, ValueFormat.Duration);
        return new DurationFieldNode(
            source.Key,
            head.Label,
            head.Help,
            head.Required,
            defaultValue,
            min,
            max,
            source.Props.Flag(SchemaKeys.AllowDays)
        );
    }

    private static (T? Default, T? Min, T? Max) ParseRange<T>(SchemaProps props, TemporalFormat<T> format)
        where T : struct =>
        (
            props.OptionalParsed(SchemaKeys.Default, format),
            props.OptionalParsed(SchemaKeys.Min, format),
            props.OptionalParsed(SchemaKeys.Max, format)
        );
}
