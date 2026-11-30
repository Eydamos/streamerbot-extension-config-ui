using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Tests.Model;

/// <summary>Short ways to build model objects in tests.</summary>
internal static class ModelTestData
{
    public static LocalizedText Localized(string english) =>
        new(new[] { new KeyValuePair<string, string>("en", english) });

    public static SemanticVersion Version(string text)
    {
        if (!SemanticVersion.TryParse(text, out SemanticVersion version))
        {
            throw new ArgumentException("Not a valid version: " + text, nameof(text));
        }

        return version;
    }

    public static TextFieldNode TextField(string key) => new(key, Localized(key), null, true, null, null);

    public static BoolFieldNode Bool(string key, bool defaultValue = false) =>
        new(key, Localized(key), null, defaultValue, false);

    public static PageNode Page(string key, params Node[] children) => new(key, Localized(key), null, null, children);

    public static GroupNode Group(string key, BoolFieldNode? groupSwitch, params FieldNode[] children) =>
        new(key, Localized(key), null, false, groupSwitch, children);

    /// <summary>A text from pairs of language and text, for example <c>Texts("en", "Hello", "de", "Hallo")</c>.</summary>
    public static LocalizedText Texts(params string[] cultureAndTextPairs)
    {
        var entries = new List<KeyValuePair<string, string>>();
        for (int index = 0; index < cultureAndTextPairs.Length; index += 2)
        {
            entries.Add(new KeyValuePair<string, string>(cultureAndTextPairs[index], cultureAndTextPairs[index + 1]));
        }

        return new LocalizedText(entries);
    }

    /// <summary>An array of strings. Passing a <c>params</c> array avoids constant array arguments in the tests.</summary>
    public static string[] Strs(params string[] values) => values;

    /// <summary>An array of nodes. Passing a <c>params</c> array avoids constant array arguments in the tests.</summary>
    public static Node[] Nodes(params Node[] nodes) => nodes;

    public static IntegerFieldNode Integer(
        string key,
        long? defaultValue = null,
        long? min = null,
        long? max = null,
        long? step = null
    ) => new(key, Localized(key), null, true, defaultValue, min, max, step, false);

    public static DecimalFieldNode Decimal(
        string key,
        decimal? defaultValue = null,
        decimal? min = null,
        decimal? max = null,
        decimal? step = null
    ) => new(key, Localized(key), null, true, defaultValue, min, max, step, false);

    public static ChoiceFieldNode Choice(string key, string? defaultValue, params string[] values) =>
        new(
            key,
            Localized(key),
            null,
            true,
            values.Select(value => new ChoiceOption(value, Localized(value))).ToList(),
            defaultValue
        );

    public static MultiChoiceFieldNode MultiChoice(
        string key,
        bool required,
        string[]? defaultValue,
        int? minSelected,
        int? maxSelected,
        params string[] values
    ) =>
        new(
            key,
            Localized(key),
            null,
            required,
            values.Select(value => new ChoiceOption(value, Localized(value))).ToList(),
            defaultValue,
            minSelected,
            maxSelected,
            false
        );

    public static TimeFieldNode Time(
        string key,
        TimeSpan? defaultValue = null,
        TimeSpan? min = null,
        TimeSpan? max = null
    ) => new(key, Localized(key), null, true, defaultValue, min, max);

    public static DateFieldNode Date(
        string key,
        DateTime? defaultValue = null,
        DateTime? min = null,
        DateTime? max = null
    ) => new(key, Localized(key), null, true, defaultValue, min, max);

    public static DateTimeFieldNode DateTimeField(
        string key,
        DateTime? defaultValue = null,
        DateTime? min = null,
        DateTime? max = null
    ) => new(key, Localized(key), null, true, defaultValue, min, max);

    public static DurationFieldNode Duration(
        string key,
        TimeSpan? defaultValue = null,
        TimeSpan? min = null,
        TimeSpan? max = null
    ) => new(key, Localized(key), null, true, defaultValue, min, max, false);

    public static ConfigDescription Description(params Node[] root) =>
        new("anna", "demo", null, Version("1.0.0"), null, root);
}
