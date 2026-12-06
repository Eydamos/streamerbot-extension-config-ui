using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>
/// Runs the code examples of the wiki. Every public static method without parameters in ExtensionConfigUi.Examples that
/// returns a <see cref="ConfigDefinition"/> is an example and must run without an exception. The example files also have
/// to compile the way an inline action is compiled, against only mscorlib, ExtensionConfigUi.dll and the host interface.
/// </summary>
[TestFixture]
public class ExamplesTests
{
    private static readonly string[] _allowedUsings =
    {
        "using System;",
        "using ExtensionConfigUi.Api;",
        "using ExtensionConfigUi.Api.Exceptions;",
        "using ExtensionConfigUi.Api.Results;",
        "using Streamer.bot.Plugin.Interface;",
    };
    private static readonly Assembly _examples = typeof(DescribingAConfig).Assembly;

    private static IEnumerable<MethodInfo> ExampleMethods() =>
        _examples
            .GetTypes()
            .Where(type => type.IsPublic && type.IsAbstract && type.IsSealed)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.GetParameters().Length == 0 && method.ReturnType == typeof(ConfigDefinition));

    private static IEnumerable<TestCaseData> Examples() =>
        ExampleMethods()
            .Select(method => new TestCaseData(method).SetName(method.DeclaringType!.Name + "." + method.Name));

    [Test]
    public void ExampleProject_HasExamples() => Assert.That(ExampleMethods().Count(), Is.GreaterThan(10));

    [TestCaseSource(nameof(Examples))]
    public void Example_Runs_AndReturnsADefinition(MethodInfo example)
    {
        object? result = example.Invoke(null, null);

        Assert.That(result, Is.InstanceOf<ConfigDefinition>());
    }

    [Test]
    public void Example_WithCollectedProblems_ListsEveryProblem()
    {
        string message = ConfigErrors.CollectedProblems();

        Assert.That(message, Does.Contain("[goal]").And.Contain("[mode]"));
        Assert.That(message, Does.Contain("(3 problems)"));
    }

    [Test]
    public void Example_WithInvalidKey_ReportsTheKey()
    {
        string message = ConfigErrors.InvalidKey();

        Assert.That(message, Does.Contain("Enabled"));
    }

    [Test]
    public void ExampleFiles_CompileAgainstOnlyMscorlibTheLibraryAndTheHostInterface()
    {
        string[] files = ExampleFiles();
        Assert.That(files, Is.Not.Empty);

        MetadataReference[] references =
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(ConfigBuilder).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(IInlineInvokeProxy).Assembly.Location),
        };
        var parseOptions = new CSharpParseOptions(LanguageVersion.CSharp7_3);
        IEnumerable<SyntaxTree> trees = files.Select(file =>
            CSharpSyntaxTree.ParseText(File.ReadAllText(file), parseOptions, file)
        );
        var compilation = CSharpCompilation.Create(
            "ExamplesProbe",
            trees,
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        var errors = compilation
            .GetDiagnostics()
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Select(diagnostic => diagnostic.ToString())
            .ToList();

        Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
    }

    [Test]
    public void ExampleFiles_UseOnlySystemTheLibraryAndTheHostNamespaces()
    {
        string[] usings = ExampleFiles()
            .SelectMany(File.ReadAllLines)
            .Where(line => line.StartsWith("using ", StringComparison.Ordinal))
            .Select(line => line.Trim())
            .Distinct()
            .ToArray();

        Assert.That(usings, Is.EquivalentTo(_allowedUsings));
    }

    // The source files of the example project, in all its folders but without the build output.
    private static string[] ExampleFiles()
    {
        string root = FindExamplesFolder();
        return Directory
            .GetFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(file =>
            {
                string relative = file.Substring(root.Length + 1);
                return !relative.StartsWith("obj" + Path.DirectorySeparatorChar, StringComparison.Ordinal)
                    && !relative.StartsWith("bin" + Path.DirectorySeparatorChar, StringComparison.Ordinal);
            })
            .ToArray();
    }

    // Walks up from the test output folder to the repository and returns the folder of the example project.
    private static string FindExamplesFolder()
    {
        for (
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            directory != null;
            directory = directory.Parent
        )
        {
            string candidate = Path.Combine(directory.FullName, "ExtensionConfigUi.Examples");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException(
            "The folder ExtensionConfigUi.Examples was not found above the test output."
        );
    }
}
