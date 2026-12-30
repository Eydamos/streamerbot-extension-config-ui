using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Internal;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>
/// Compiles code the way an author's inline action is compiled, against only mscorlib, ExtensionConfigUi.dll and the
/// host interface. The Streamer.bot inline compiler knows even fewer assemblies than a normal project, so this is
/// deliberately strict.
/// </summary>
[TestFixture]
public class ConsumerCompileTests
{
    // The oldest language version we support in examples, so they also compile with an older Roslyn in the host.
    private static readonly CSharpParseOptions _parseOptions = new(LanguageVersion.CSharp7_3);

    [Test]
    public void Snippet_UsingOnlyMscorlib_Compiles()
    {
        List<string> errors = Compile(
            "using System; public static class Probe { public static object Run() { return new object(); } }"
        );

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
    }

    [Test]
    public void Snippet_CatchingTheConfigExceptionsAndReadingProblems_Compiles()
    {
        const string source =
            @"
using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;

public static class Probe
{
    public static void Run()
    {
        try
        {
        }
        catch (ConfigDefinitionException exception)
        {
            foreach (ConfigProblem problem in exception.Problems)
            {
                Console.WriteLine(problem.Key + "": "" + problem.Message);
            }
        }
        catch (ConfigException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }
}";

        List<string> errors = Compile(source);

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
    }

    // The two examples of the plan, as an author writes them in an inline action.
    [Test]
    public void Example_SimpleConfig_Compiles()
    {
        const string source =
            @"
using System;
using ExtensionConfigUi.Api;

public static class Example
{
    public static ConfigDefinition Build()
    {
        return ConfigBuilder.Create(""anna"", ""subathon"")
            .Version(""1.2.0"")
            .Text(""greeting"", f => f
                .Label(""Greeting"")
                .Label(""de"", ""Begrüßung"")
                .Default(""Hello""))
            .Decimal(""volume"", f => f
                .Label(""Volume"")
                .Min(0).Max(1).Step(0.1m)
                .Default(0.5m))
            .Choice(""mode"", f => f
                .Label(""Mode"")
                .Optional()
                .Option(""fast"", ""Fast"")
                .Option(""slow"", o => o.Label(""Slow"").Label(""de"", ""Langsam"")))
            .Build();
    }
}";

        List<string> errors = Compile(source);

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
    }

    [Test]
    public void Example_ConfigWithPagesGroupsAndAllFieldTypes_Compiles()
    {
        const string source =
            @"
using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;

public static class Example
{
    public static ConfigDefinition Build()
    {
        return ConfigBuilder.Create(""anna"", ""streaming"")
            .Title(""Streaming"")
            .RequireLibrary(""1.0.0"")
            .Page(""platforms"", p => p.Title(""Platforms"").Icon(""Globe"")
                .Page(""twitch"", t => t.Title(""Twitch"").Subtitle(""Chat and rewards"")
                    .Group(""emotes"", g => g.Title(""Emote Handlers"").Help(""Which emotes to show."").Expanded()
                        .Switch(""emotes_enabled"", defaultOn: true)
                        .Bool(""bttv"", f => f.Label(""BetterTTV"").AsCheckbox())
                        .Integer(""limit"", f => f.Label(""Limit"").Min(1).Max(50).NoSlider().Optional())
                        .MultiChoice(""tags"", f => f.Label(""Tags"").Option(""a"", ""A"").Option(""b"", ""B"").Default(""a"").MinSelected(1).MaxSelected(2).AsList())
                        .Duration(""cooldown"", f => f.Label(""Cooldown"").AllowDays().Optional())
                        .Time(""start"", f => f.Label(""Start"").Default(TimeSpan.FromHours(18)))
                        .Date(""day"", f => f.Label(""Day"").Default(new DateTime(2026, 12, 24)))
                        .DateTime(""at"", f => f.Label(""At"").Optional())
                        .Text(""note"", f => f.Label(""Note"").Multiline(4).Optional()))))
            .Build();
    }

    public static void Report()
    {
        try
        {
            Build();
        }
        catch (ConfigDefinitionException exception)
        {
            foreach (ConfigProblem problem in exception.Problems)
            {
                Console.WriteLine(problem.Key + "": "" + problem.Message);
            }
        }
    }
}";

        List<string> errors = Compile(source);

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
    }

    // The two examples exactly as the sub plan 01-a writes them.
    [Test]
    public void Example_OfTheSubPlan_Compile()
    {
        const string first =
            @"
using ExtensionConfigUi.Api;
public static class First
{
    public static ConfigDefinition Run()
    {
        var definition = ConfigBuilder.Create(""anna"", ""subathon"")
            .Version(""1.2.0"")
            .Text(""greeting"", f => f
                .Label(""Greeting"")
                .Label(""de"", ""Begrüßung"")
                .Default(""Hello""))
            .Decimal(""volume"", f => f
                .Label(""Volume"")
                .Min(0).Max(1).Step(0.1m)
                .Default(0.5m))
            .Choice(""mode"", f => f
                .Label(""Mode"")
                .Optional()
                .Option(""fast"", ""Fast"")
                .Option(""slow"", ""Slow""))
            .Build();
        return definition;
    }
}";
        const string second =
            @"
using ExtensionConfigUi.Api;
public static class Second
{
    public static ConfigDefinition Run()
    {
        var definition = ConfigBuilder.Create(""anna"", ""streaming"")
            .Title(""Streaming"")
            .Page(""platforms"", p => p.Title(""Platforms"").Icon(""Globe"")
                .Page(""twitch"", t => t.Title(""Twitch"")
                    .Group(""emotes"", g => g.Title(""Emote Handlers"").Expanded()
                        .Switch(""emotes_enabled"")
                        .Bool(""bttv"", f => f.Label(""BetterTTV""))
                        .Bool(""seventv"", f => f.Label(""SevenTV""))
                        .Duration(""cooldown"", f => f.Label(""Cooldown"").AllowDays().Optional()))))
            .Build();
        return definition;
    }
}";

        List<string> errors = Compile(first, second);

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
    }

    // The reader is the one type that takes the CPH object of the host, so the compile has to know that reference.
    [Test]
    public void Example_ReadingAConfigInAnAction_Compiles()
    {
        const string source =
            @"
using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using Streamer.bot.Plugin.Interface;

public class CPHInline
{
    public IInlineInvokeProxy CPH;

    public bool Execute()
    {
        try
        {
            var reader = new ConfigReader(CPH, ""subathon"", ""anna"");
            string greeting = reader.Get<string>(""greeting"");
            int volume = reader.Get(""volume"", 50);
            int limit = reader.GetOrNull<int>(""limit"") ?? 10;
            TimeSpan? start = reader.GetOrNull<TimeSpan>(""start"");
            string note = reader.GetStringOrNull(""note"");
            string[] tags;
            if (reader.TryGet(""tags"", out tags))
            {
                Console.WriteLine(tags.Length);
            }

            foreach (ConfigWarning warning in reader.Warnings)
            {
                Console.WriteLine(warning.Code + "": "" + warning.Message);
            }

            return greeting != null && volume > limit && start.HasValue && note != null;
        }
        catch (ConfigNotFoundException)
        {
            return false;
        }
        catch (ConfigKeyException)
        {
            return false;
        }
        catch (ConfigTypeException)
        {
            return false;
        }
        catch (ConfigEmptyValueException)
        {
            return false;
        }
        catch (ConfigUnreadableException)
        {
            return false;
        }
    }
}";

        List<string> errors = Compile(source);

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
    }

    // The config window is shown from an action too. The result has to be usable without a reference to WPF.
    [Test]
    public void Example_ShowingTheConfigWindowInAnAction_Compiles()
    {
        const string source =
            @"
using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using Streamer.bot.Plugin.Interface;

public class CPHInline
{
    public IInlineInvokeProxy CPH;

    public bool Execute()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create(""anna"", ""subathon"")
            .RequireLibrary(""0.5.0"")
            .Text(""greeting"", f => f.Label(""Greeting""))
            .Build();

        ConfigUiResult result = ConfigUi.Show(definition, CPH);
        if (result.Status == ConfigUiStatus.Conflict)
        {
            foreach (ConfigConflict conflict in result.Conflicts)
            {
                Console.WriteLine(conflict.Variable + "": "" + conflict.StoredAuthor);
            }
        }
        else if (result.Status == ConfigUiStatus.LibraryTooOld)
        {
            Console.WriteLine(result.InstalledVersion + "" < "" + result.RequiredVersion);
        }

        foreach (ConfigWarning warning in result.Warnings)
        {
            Console.WriteLine(warning.Code + "": "" + warning.Message);
        }

        return result.IsSaved;
    }
}";

        List<string> errors = Compile(source);

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
    }

    // Controls for the harness: it has to reject assemblies the inline compiler does not know, otherwise a passing
    // test would prove nothing.

    [Test]
    public void Snippet_UsingSystemDll_DoesNotCompile()
    {
        List<string> errors = Compile(
            "public static class Probe { public static object Run() { return new System.Uri(\"http://localhost\"); } }"
        );

        Assert.That(errors, Is.Not.Empty);
    }

    [Test]
    public void Snippet_UsingWpf_DoesNotCompile()
    {
        List<string> errors = Compile(
            "public static class Probe { public static object Run() { return new System.Windows.Window(); } }"
        );

        Assert.That(errors, Is.Not.Empty);
    }

    // Compiles the source with exactly three references (mscorlib, the library, the host interface). Returns the errors.
    private static List<string> Compile(params string[] sources)
    {
        MetadataReference[] references =
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(Guard).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(IInlineInvokeProxy).Assembly.Location),
        };
        IEnumerable<SyntaxTree> trees = sources.Select(source => CSharpSyntaxTree.ParseText(source, _parseOptions));
        var compilation = CSharpCompilation.Create(
            "ConsumerProbe",
            trees,
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        return compilation
            .GetDiagnostics()
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Select(diagnostic => diagnostic.ToString())
            .ToList();
    }
}
