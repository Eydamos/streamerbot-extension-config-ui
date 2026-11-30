using System;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Builders.Fields;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Api.Builders.BuilderTestHelper;

namespace ExtensionConfigUi.Tests.Api.Builders.Fields;

/// <summary>What every field builder shares: label, help text, optional and the fluent style. Uses the text builder.</summary>
[TestFixture]
public class CommonFieldBuilderTests
{
    private static TextFieldNode Build(TextFieldBuilder builder, BuildContext? context = null) =>
        builder.Build("greeting", context ?? new BuildContext());

    [Test]
    public void Field_IsRequiredByDefault()
    {
        Assert.That(Build(new TextFieldBuilder()).Required, Is.True);
    }

    [Test]
    public void Optional_MakesTheFieldOptional()
    {
        Assert.That(Build(new TextFieldBuilder().Optional()).Required, Is.False);
    }

    [Test]
    public void Optional_CalledTwice_ReportsSetTwice()
    {
        var context = new BuildContext();

        Build(new TextFieldBuilder().Optional().Optional(), context);

        AssertSetTwice(context, "greeting", "Optional");
    }

    [Test]
    public void Methods_ReturnTheSameBuilder_SoTheyCanBeChained()
    {
        var builder = new TextFieldBuilder();

        Assert.That(builder.Label("a"), Is.SameAs(builder));
        Assert.That(builder.Label("de", "b"), Is.SameAs(builder));
        Assert.That(builder.Help("c"), Is.SameAs(builder));
        Assert.That(builder.Help("de", "d"), Is.SameAs(builder));
        Assert.That(builder.Optional(), Is.SameAs(builder));
    }

    [Test]
    public void Label_WithoutCulture_IsEnglish()
    {
        TextFieldNode node = Build(new TextFieldBuilder().Label("Greeting"));

        Assert.That(node.Label.TryGet("en", out string text), Is.True);
        Assert.That(text, Is.EqualTo("Greeting"));
    }

    [Test]
    public void Label_WithCulture_AddsAnotherLanguage()
    {
        TextFieldNode node = Build(new TextFieldBuilder().Label("Greeting").Label("de", "Begrüßung"));

        Assert.That(node.Label.Entries, Has.Count.EqualTo(2));
        Assert.That(node.Label.TryGet("de", out string text), Is.True);
        Assert.That(text, Is.EqualTo("Begrüßung"));
    }

    [Test]
    public void Label_NeverSet_IsAnEmptyText_SoTheValidatorCanReportIt()
    {
        Assert.That(Build(new TextFieldBuilder()).Label.Entries, Is.Empty);
    }

    [Test]
    public void Label_SetTwiceForTheSameLanguage_IsKeptAsDuplicate_NotAsSetTwice()
    {
        var context = new BuildContext();

        TextFieldNode node = Build(new TextFieldBuilder().Label("A").Label("B"), context);

        Assert.That(node.Label.HasDuplicates, Is.True);
        AssertNoProblems(context);
    }

    [Test]
    public void Help_NotSet_IsNull()
    {
        Assert.That(Build(new TextFieldBuilder()).Help, Is.Null);
    }

    [Test]
    public void Help_Set_HoldsTheTexts()
    {
        TextFieldNode node = Build(new TextFieldBuilder().Help("Shown to viewers.").Help("de", "Für Zuschauer."));

        Assert.That(node.Help, Is.Not.Null);
        Assert.That(node.Help!.Entries, Has.Count.EqualTo(2));
    }

    [Test]
    public void LabelAndHelp_RejectNullArguments()
    {
        var builder = new TextFieldBuilder();

        Assert.Throws<ArgumentNullException>(() => builder.Label(null!));
        Assert.Throws<ArgumentNullException>(() => builder.Label(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => builder.Label("de", null!));
        Assert.Throws<ArgumentNullException>(() => builder.Help(null!));
        Assert.Throws<ArgumentNullException>(() => builder.Help(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => builder.Help("de", null!));
    }

    [Test]
    public void Build_CanBeCalledTwice_AndGivesTwoEqualNodes()
    {
        TextFieldBuilder builder = new TextFieldBuilder().Label("Greeting").Default("Hello");

        TextFieldNode first = Build(builder);
        TextFieldNode second = Build(builder);

        Assert.That(second, Is.Not.SameAs(first));
        Assert.That(second.Default, Is.EqualTo(first.Default));
    }

    [Test]
    public void Build_ReportsEverySetterThatWasCalledTwice()
    {
        var context = new BuildContext();

        Build(new TextFieldBuilder().Default("a").Default("b").Multiline(2).Multiline(3), context);

        AssertSetTwice(context, "greeting", "Default");
        AssertSetTwice(context, "greeting", "Multiline");
        Assert.That(context.Problems, Has.Count.EqualTo(2));
    }

    [Test]
    public void BoolFieldBuilder_HasNoOptionalMethod_BecauseABoolIsAlwaysRequired()
    {
        MethodInfo? optional = typeof(BoolFieldBuilder).GetMethod("Optional");

        Assert.That(optional, Is.Null);
    }

    [Test]
    public void AllOtherFieldBuilders_HaveAnOptionalMethod()
    {
        Type[] builders =
        {
            typeof(TextFieldBuilder),
            typeof(IntegerFieldBuilder),
            typeof(DecimalFieldBuilder),
            typeof(ChoiceFieldBuilder),
            typeof(MultiChoiceFieldBuilder),
            typeof(TimeFieldBuilder),
            typeof(DateFieldBuilder),
            typeof(DateTimeFieldBuilder),
            typeof(DurationFieldBuilder),
        };

        foreach (Type builder in builders)
        {
            Assert.That(builder.GetMethod("Optional"), Is.Not.Null, builder.Name);
        }
    }
}
