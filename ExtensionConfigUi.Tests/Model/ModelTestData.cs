using System;
using System.Collections.Generic;
using ExtensionConfigUi.Model;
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

    public static ConfigDescription Description(params Node[] root) =>
        new("anna", "demo", null, Version("1.0.0"), null, root);
}
