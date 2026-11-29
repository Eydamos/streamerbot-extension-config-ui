using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Internal;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>
/// Compiles code the way an author's inline action is compiled, against only mscorlib and ExtensionConfigUi.dll. The
/// Streamer.bot inline compiler knows even fewer assemblies than a normal project, so this is deliberately strict.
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

    // Compiles the source with exactly two references and returns the error messages.
    private static List<string> Compile(params string[] sources)
    {
        MetadataReference[] references =
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(Guard).Assembly.Location),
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
