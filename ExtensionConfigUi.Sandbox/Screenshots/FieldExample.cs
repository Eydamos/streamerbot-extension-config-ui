using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using ExtensionConfigUi.Api;

namespace ExtensionConfigUi.Sandbox.Screenshots;

/// <summary>
/// An example of a field type in ExtensionConfigUi.Examples and the file name of its screenshot. The examples of a field type are
/// the methods of the class <c>&lt;Type&gt;Examples</c>, so <c>IntegerExamples.MinOnly</c> becomes <c>integer-min-only.png</c>. An
/// example whose name ends with <c>Opened</c> is taken with its pop-up open.
/// </summary>
internal sealed class FieldExample
{
    private const string _classSuffix = "Examples";
    private const string _openedSuffix = "Opened";

    private readonly MethodInfo _method;

    private FieldExample(MethodInfo method, string fileName, bool opened)
    {
        _method = method;
        FileName = fileName;
        Opened = opened;
    }

    public string FileName { get; }

    public bool Opened { get; }

    public static IReadOnlyList<FieldExample> All() =>
        typeof(IntegerExamples)
            .Assembly.GetTypes()
            .Where(type =>
                type.IsPublic
                && type.IsAbstract
                && type.IsSealed
                && type.Name.EndsWith(_classSuffix, StringComparison.Ordinal)
            )
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.GetParameters().Length == 0 && method.ReturnType == typeof(ConfigDefinition))
            .Select(Create)
            .OrderBy(example => example.FileName, StringComparer.Ordinal)
            .ToList();

    public ConfigDefinition Build() => (ConfigDefinition)_method.Invoke(null, null)!;

    private static FieldExample Create(MethodInfo method)
    {
        string typeName = method.DeclaringType!.Name;
        string fieldType = typeName.Substring(0, typeName.Length - _classSuffix.Length);
        return new FieldExample(
            method,
            ToKebabCase(fieldType) + "-" + ToKebabCase(method.Name) + ".png",
            method.Name.EndsWith(_openedSuffix, StringComparison.Ordinal)
        );
    }

    private static string ToKebabCase(string name) =>
        Regex.Replace(name, "(?<=[a-z0-9])(?=[A-Z])", "-").ToLowerInvariant();
}
