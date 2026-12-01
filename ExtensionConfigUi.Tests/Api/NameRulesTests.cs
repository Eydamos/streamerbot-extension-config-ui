using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Api.ConfigBuilderTestHelper;

namespace ExtensionConfigUi.Tests.Api;

/// <summary>Names and keys that break the naming rules are rejected as soon as the builder method is called.</summary>
[TestFixture]
public class NameRulesTests
{
    private static readonly string[] _invalidNames =
    {
        "",
        "Anna",
        "1anna",
        "_anna",
        "anna-x",
        "anna x",
        "anna.x",
        "ä",
        "anna\n",
    };

    private static readonly string _tooLong = new('a', 65);

    private static readonly string _longestAllowed = new('a', 64);

    // One way to add each kind of node with a given key, to check that every method validates its key.
    private static IEnumerable<TestCaseData> AddMethods()
    {
        yield return Case("Text", (builder, key) => builder.Text(key, field => { }));
        yield return Case("Integer", (builder, key) => builder.Integer(key, field => { }));
        yield return Case("Decimal", (builder, key) => builder.Decimal(key, field => { }));
        yield return Case("Bool", (builder, key) => builder.Bool(key, field => { }));
        yield return Case("Choice", (builder, key) => builder.Choice(key, field => { }));
        yield return Case("MultiChoice", (builder, key) => builder.MultiChoice(key, field => { }));
        yield return Case("Time", (builder, key) => builder.Time(key, field => { }));
        yield return Case("Date", (builder, key) => builder.Date(key, field => { }));
        yield return Case("DateTime", (builder, key) => builder.DateTime(key, field => { }));
        yield return Case("Duration", (builder, key) => builder.Duration(key, field => { }));
        yield return Case("Page", (builder, key) => builder.Page(key, page => { }));
        yield return Case("Group", (builder, key) => builder.Group(key, group => { }));
        yield return Case("PageInPage", (builder, key) => builder.Page("outer", page => page.Page(key, inner => { })));
        yield return Case("GroupInPage", (builder, key) =>
            builder.Page("outer", page => page.Group(key, group => { }))
        );
        yield return Case("FieldInGroup", (builder, key) =>
            builder.Group("outer", group => group.Text(key, field => { }))
        );
        yield return Case("Switch", (builder, key) => builder.Group("outer", group => group.Switch(key)));
    }

    private static TestCaseData Case(string name, Action<ConfigBuilder, string> add) =>
        new TestCaseData(add).SetName("Key_" + name);

    [TestCase("a")]
    [TestCase("anna")]
    [TestCase("anna_2")]
    [TestCase("a1")]
    public void Create_ValidAuthorAndName_Works(string value)
    {
        Assert.DoesNotThrow(() => ConfigBuilder.Create(value, value));
    }

    [Test]
    public void Create_WithTheLongestAllowedNames_Works()
    {
        Assert.DoesNotThrow(() => ConfigBuilder.Create(_longestAllowed, _longestAllowed));
    }

    [Test]
    public void Create_WithNull_ThrowsArgumentNull()
    {
        Assert.Throws<ArgumentNullException>(() => ConfigBuilder.Create(null!, "demo"));
        Assert.Throws<ArgumentNullException>(() => ConfigBuilder.Create("anna", null!));
    }

    [Test]
    public void Create_WithAnInvalidAuthor_ThrowsOneAuthorInvalidProblem()
    {
        foreach (string author in _invalidNames)
        {
            ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(
                () => ConfigBuilder.Create(author, "demo"),
                author
            );

            AssertSingleProblem(exception!, ProblemCode.AuthorInvalid, null);
        }
    }

    [Test]
    public void Create_WithAnInvalidName_ThrowsOneNameInvalidProblem()
    {
        foreach (string name in _invalidNames)
        {
            ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(
                () => ConfigBuilder.Create("anna", name),
                name
            );

            AssertSingleProblem(exception!, ProblemCode.NameInvalid, null);
        }
    }

    [Test]
    public void Create_WithATooLongAuthorOrName_ThrowsIdentifierTooLong()
    {
        ConfigDefinitionException? author = Assert.Throws<ConfigDefinitionException>(() =>
            ConfigBuilder.Create(_tooLong, "demo")
        );
        ConfigDefinitionException? name = Assert.Throws<ConfigDefinitionException>(() =>
            ConfigBuilder.Create("anna", _tooLong)
        );

        AssertSingleProblem(author!, ProblemCode.IdentifierTooLong, null);
        AssertSingleProblem(name!, ProblemCode.IdentifierTooLong, null);
    }

    [TestCase("demo_schema")]
    [TestCase("demo_backup")]
    [TestCase("a_schema")]
    public void Create_WithAReservedSuffix_ThrowsNameReservedSuffix(string name)
    {
        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() =>
            ConfigBuilder.Create("anna", name)
        );

        AssertSingleProblem(exception!, ProblemCode.NameReservedSuffix, null);
    }

    [TestCase("schema")]
    [TestCase("backup")]
    [TestCase("schema_demo")]
    [TestCase("backup_x")]
    public void Create_WithTheReservedWordsNotAtTheEnd_Works(string name)
    {
        Assert.DoesNotThrow(() => ConfigBuilder.Create("anna", name));
    }

    [Test]
    public void Create_TheReservedSuffixIsOnlyForTheConfigName_NotForTheAuthor()
    {
        Assert.DoesNotThrow(() => ConfigBuilder.Create("anna_schema", "demo"));
    }

    [Test]
    public void Message_NamesTheValueAndTheRule()
    {
        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() =>
            ConfigBuilder.Create("Anna", "demo")
        );

        Assert.That(
            exception!.Problems[0].Message,
            Does.Contain("author name").And.Contain("'Anna'").And.Contain("lowercase")
        );
    }

    [TestCaseSource(nameof(AddMethods))]
    public void Key_Invalid_ThrowsOneKeyInvalidProblemWithTheKey(Action<ConfigBuilder, string> add)
    {
        foreach (string key in _invalidNames)
        {
            var builder = ConfigBuilder.Create("anna", "demo");

            ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(
                () => add(builder, key),
                key
            );

            AssertSingleProblem(exception!, ProblemCode.KeyInvalid, key);
        }
    }

    [TestCaseSource(nameof(AddMethods))]
    public void Key_TooLong_ThrowsIdentifierTooLongWithTheKey(Action<ConfigBuilder, string> add)
    {
        var builder = ConfigBuilder.Create("anna", "demo");

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => add(builder, _tooLong));

        AssertSingleProblem(exception!, ProblemCode.IdentifierTooLong, _tooLong);
    }

    [TestCaseSource(nameof(AddMethods))]
    public void Key_Null_ThrowsArgumentNull(Action<ConfigBuilder, string> add)
    {
        var builder = ConfigBuilder.Create("anna", "demo");

        Assert.Throws<ArgumentNullException>(() => add(builder, null!));
    }

    [TestCaseSource(nameof(AddMethods))]
    public void Key_Valid_Works(Action<ConfigBuilder, string> add)
    {
        var builder = ConfigBuilder.Create("anna", "demo");

        Assert.DoesNotThrow(() => add(builder, _longestAllowed));
    }

    [Test]
    public void Key_Invalid_DoesNotRunTheLambda()
    {
        bool called = false;
        var builder = ConfigBuilder.Create("anna", "demo");

        Assert.Throws<ConfigDefinitionException>(() => builder.Text("Bad", field => called = true));

        Assert.That(called, Is.False);
    }

    [Test]
    public void Lambda_Null_ThrowsArgumentNull()
    {
        var builder = ConfigBuilder.Create("anna", "demo");

        Assert.Throws<ArgumentNullException>(() => builder.Text("a", null!));
        Assert.Throws<ArgumentNullException>(() => builder.Page("p", null!));
        Assert.Throws<ArgumentNullException>(() => builder.Group("g", null!));
    }
}
