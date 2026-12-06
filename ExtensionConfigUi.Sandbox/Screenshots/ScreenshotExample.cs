using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using ExtensionConfigUi.Api;

namespace ExtensionConfigUi.Sandbox.Screenshots;

/// <summary>
/// An example in ExtensionConfigUi.Examples and how to take its screenshot. The examples are the methods of the classes
/// <c>&lt;Name&gt;Examples</c>. The screenshot goes to a folder named like the wiki page of the class, so
/// <c>IntegerExamples.MinOnly</c> becomes <c>Field-Types/Integer/min-only.png</c> and <c>ConfigWindowExamples.Pages</c> becomes
/// <c>Config-Window/pages.png</c>. The name of the method tells what the screenshot shows:
/// <list type="bullet">
/// <item><c>...Opened</c>: the first pop-up is open.</item>
/// <item><c>...Light</c>: the light theme instead of the dark theme.</item>
/// <item><c>...WithErrors</c>: every field is checked first, so the errors show.</item>
/// <item><c>...Folder</c>: the first page with pages below it is chosen.</item>
/// </list>
/// The screenshots of <see cref="ConfigWindowExamples"/> and <see cref="GroupsAndPagesExamples"/> show the whole window,
/// all others only the fields.
/// </summary>
internal sealed class ScreenshotExample
{
    private const string _classSuffix = "Examples";
    private const string _fieldTypesFolder = "Field-Types";

    // The classes whose screenshots show the whole window, each with its folder in the wiki.
    private static readonly Dictionary<Type, string> _wholeWindowFolders = new()
    {
        { typeof(ConfigWindowExamples), "Config-Window" },
        { typeof(GroupsAndPagesExamples), "Groups-and-Pages" },
    };

    private readonly MethodInfo _method;

    private ScreenshotExample(MethodInfo method, string imagePath)
    {
        _method = method;
        ImagePath = imagePath;
    }

    public string ImagePath { get; }

    public bool WholeWindow => _wholeWindowFolders.ContainsKey(_method.DeclaringType!);

    public bool Opened => EndsWith("Opened");

    public bool Light => EndsWith("Light");

    public bool WithErrors => EndsWith("WithErrors");

    public bool Folder => EndsWith("Folder");

    public static IReadOnlyList<ScreenshotExample> All() =>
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
            .OrderBy(example => example.ImagePath, StringComparer.Ordinal)
            .ToList();

    public ConfigDefinition Build() => (ConfigDefinition)_method.Invoke(null, null)!;

    private static ScreenshotExample Create(MethodInfo method)
    {
        Type type = method.DeclaringType!;
        if (!_wholeWindowFolders.TryGetValue(type, out string? folder))
        {
            folder = _fieldTypesFolder + "/" + type.Name.Substring(0, type.Name.Length - _classSuffix.Length);
        }

        return new ScreenshotExample(method, folder + "/" + ToKebabCase(method.Name) + ".png");
    }

    private bool EndsWith(string suffix) => _method.Name.EndsWith(suffix, StringComparison.Ordinal);

    private static string ToKebabCase(string name) =>
        Regex.Replace(name, "(?<=[a-z0-9])(?=[A-Z])", "-").ToLowerInvariant();
}
