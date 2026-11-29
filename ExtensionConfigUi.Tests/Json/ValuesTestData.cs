using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json;

/// <summary>A description with one field of every kind and short ways to read and check stored values.</summary>
internal static class ValuesTestData
{
    public const string Header = "\"$format\":\"1.0.0\",\"$version\":\"1.2.0\",\"$author\":\"anna.demo\"";

    public static ConfigDescription Description { get; } =
        ConfigBuilder
            .Create("anna", "demo")
            .Version("1.2.0")
            .Text("greeting", f => f.Label("Greeting").Default("Hello"))
            .Text("note", f => f.Label("Note").Optional())
            .Text("nick", f => f.Label("Nick").Optional().Default("Bob"))
            .Integer("count", f => f.Label("Count").Min(0).Max(10).Step(2).Default(4))
            .Decimal("volume", f => f.Label("Volume").Min(0m).Max(1m).Step(0.1m).Default(0.5m))
            .Decimal("precise", f => f.Label("Precise").Optional())
            .Bool("enabled", f => f.Label("Enabled").Default(true))
            .Choice("mode", f => f.Label("Mode").Option("fast", "Fast").Option("slow", "Slow").Default("fast"))
            .Choice("plain", f => f.Label("Plain").Optional().Option("one", "One").Option("two", "Two"))
            .MultiChoice("tags", f =>
                f.Label("Tags")
                    .Option("a", "A")
                    .Option("b", "B")
                    .Option("c", "C")
                    .Default("a")
                    .MinSelected(1)
                    .MaxSelected(2)
            )
            .MultiChoice("extras", f => f.Label("Extras").Optional().Option("x", "X").Option("y", "Y").Default())
            .Time("start", f =>
                f.Label("Start").Min(new TimeSpan(8, 0, 0)).Max(new TimeSpan(22, 0, 0)).Default(new TimeSpan(18, 30, 0))
            )
            .Date("day", f =>
                f.Label("Day")
                    .Min(new DateTime(2026, 1, 1))
                    .Max(new DateTime(2026, 12, 31))
                    .Default(new DateTime(2026, 12, 24))
            )
            .DateTime("when", f =>
                f.Label("When").Optional().Min(new DateTime(2026, 1, 1)).Max(new DateTime(2026, 12, 31, 23, 59, 0))
            )
            .Duration("cooldown", f =>
                f.Label("Cooldown")
                    .Min(TimeSpan.FromMinutes(1))
                    .Max(TimeSpan.FromDays(100))
                    .Default(TimeSpan.FromMinutes(5))
            )
            .Group("g", g =>
                g.Title("Group").Switch("g_on", true).Text("g_text", f => f.Label("Group text").Optional())
            )
            .Build()
            .Description;

    /// <summary>One test case for every example of the wiki (every public static method in the examples project that returns a definition).</summary>
    public static IEnumerable<TestCaseData> Examples() =>
        typeof(DescribingAConfig)
            .Assembly.GetTypes()
            .Where(type => type.IsPublic && type.IsAbstract && type.IsSealed)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.GetParameters().Length == 0 && method.ReturnType == typeof(ConfigDefinition))
            .Select(method =>
                new TestCaseData(method).SetName("Example_" + method.DeclaringType!.Name + "_" + method.Name)
            );

    /// <summary>A values JSON with the metadata and the given fields, for example <c>"count":4,"mode":"fast"</c>.</summary>
    public static string Stored(string fields = "") => "{" + Header + (fields.Length == 0 ? "" : "," + fields) + "}";

    /// <summary>An array of strings. Passing a <c>params</c> array avoids constant array arguments in the tests.</summary>
    public static string[] Strs(params string[] values) => values;

    public static ValuesReadResult Read(string? json) => ValuesReader.Read(json, Description);

    public static ValuesReadResult ReadFields(string fields) => Read(Stored(fields));

    /// <summary>The warnings as <c>Code:Key</c> texts, in the order they were reported.</summary>
    public static List<string> Warnings(ValuesReadResult result) =>
        result.Warnings.Select(warning => warning.Code + ":" + warning.Key).ToList();

    public static void AssertOnlyWarning(ValuesReadResult result, ConfigWarningCode code, string? key)
    {
        Assert.That(
            Warnings(result),
            Is.EqualTo(new List<string> { code + ":" + key }),
            string.Join("; ", result.Warnings)
        );
    }

    public static void AssertNoWarnings(ValuesReadResult result)
    {
        Assert.That(result.Warnings, Is.Empty, string.Join("; ", result.Warnings));
    }
}
