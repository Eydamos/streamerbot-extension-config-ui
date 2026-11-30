using System;
using ExtensionConfigUi.Api.Builders.Fields;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Api.Builders.BuilderTestHelper;

namespace ExtensionConfigUi.Tests.Api.Builders.Fields;

[TestFixture]
public class BoolAndChoiceBuilderTests
{
    [Test]
    public void Bool_WithoutSettings_IsRequiredAndFalse()
    {
        BoolFieldNode node = new BoolFieldBuilder().Build("enabled", new BuildContext());

        Assert.That(node.Required, Is.True);
        Assert.That(node.Default, Is.False);
        Assert.That(node.AsCheckbox, Is.False);
    }

    [Test]
    public void Bool_StoresDefaultAndCheckbox()
    {
        BoolFieldNode node = new BoolFieldBuilder().Default(true).AsCheckbox().Build("enabled", new BuildContext());

        Assert.That(node.Default, Is.True);
        Assert.That(node.AsCheckbox, Is.True);
    }

    [Test]
    public void Bool_ExplicitFalseDefault_IsFalse()
    {
        Assert.That(new BoolFieldBuilder().Default(false).Build("a", new BuildContext()).Default, Is.False);
    }

    [TestCase("Default")]
    [TestCase("AsCheckbox")]
    public void Bool_SetTwice_ReportsTheSetter(string setter)
    {
        var builder = new BoolFieldBuilder();
        var context = new BuildContext();

        for (int times = 0; times < 2; times++)
        {
            if (setter == "Default")
            {
                builder.Default(true);
            }
            else
            {
                builder.AsCheckbox();
            }
        }

        builder.Build("enabled", context);

        AssertSetTwice(context, "enabled", setter);
    }

    [Test]
    public void Choice_RecordsOptionsInOrder_WithEnglishLabels()
    {
        ChoiceFieldNode node = new ChoiceFieldBuilder()
            .Option("fast", "Fast")
            .Option("slow", "Slow")
            .Build("mode", new BuildContext());

        Assert.That(node.Options, Has.Count.EqualTo(2));
        Assert.That(node.Options[0].Value, Is.EqualTo("fast"));
        Assert.That(node.Options[1].Value, Is.EqualTo("slow"));
        Assert.That(node.Options[0].Label.TryGet("en", out string label), Is.True);
        Assert.That(label, Is.EqualTo("Fast"));
    }

    [Test]
    public void Choice_OptionWithSeveralLanguages_KeepsAllLabels()
    {
        ChoiceFieldNode node = new ChoiceFieldBuilder()
            .Option("fast", option => option.Label("Fast").Label("de", "Schnell"))
            .Build("mode", new BuildContext());

        Assert.That(node.Options[0].Label.Entries, Has.Count.EqualTo(2));
        Assert.That(node.Options[0].Label.TryGet("de", out string label), Is.True);
        Assert.That(label, Is.EqualTo("Schnell"));
    }

    [Test]
    public void Choice_DuplicateOptionValues_AreKept_SoTheValidatorCanReportThem()
    {
        ChoiceFieldNode node = new ChoiceFieldBuilder()
            .Option("same", "One")
            .Option("same", "Two")
            .Build("mode", new BuildContext());

        Assert.That(node.Options, Has.Count.EqualTo(2));
    }

    [Test]
    public void Choice_Default_IsStored_AndOptionalIsSupported()
    {
        ChoiceFieldNode node = new ChoiceFieldBuilder().Optional().Default("fast").Build("mode", new BuildContext());

        Assert.That(node.Default, Is.EqualTo("fast"));
        Assert.That(node.Required, Is.False);
    }

    [Test]
    public void Choice_WithoutOptionsOrDefault_HasNone()
    {
        ChoiceFieldNode node = new ChoiceFieldBuilder().Build("mode", new BuildContext());

        Assert.That(node.Options, Is.Empty);
        Assert.That(node.Default, Is.Null);
    }

    [Test]
    public void Choice_DefaultSetTwice_ReportsSetTwice()
    {
        var context = new BuildContext();

        new ChoiceFieldBuilder().Default("a").Default("b").Build("mode", context);

        AssertSetTwice(context, "mode", "Default");
    }

    [Test]
    public void Choice_RejectsNullArguments()
    {
        var builder = new ChoiceFieldBuilder();

        Assert.Throws<ArgumentNullException>(() => builder.Option(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => builder.Option("x", (string)null!));
        Assert.Throws<ArgumentNullException>(() => builder.Option(null!, option => option.Label("x")));
        Assert.Throws<ArgumentNullException>(() => builder.Option("x", (Action<OptionBuilder>)null!));
        Assert.Throws<ArgumentNullException>(() => builder.Default(null!));
    }

    [Test]
    public void MultiChoice_RecordsOptionsInOrder_AndLanguages()
    {
        MultiChoiceFieldNode node = new MultiChoiceFieldBuilder()
            .Option("a", "A")
            .Option("b", option => option.Label("B").Label("de", "Be"))
            .Build("tags", new BuildContext());

        Assert.That(node.Options, Has.Count.EqualTo(2));
        Assert.That(node.Options[1].Label.Entries, Has.Count.EqualTo(2));
    }

    [Test]
    public void MultiChoice_Default_StoresTheValues()
    {
        MultiChoiceFieldNode node = new MultiChoiceFieldBuilder().Default("a", "b").Build("tags", new BuildContext());

        Assert.That(node.Default, Has.Count.EqualTo(2));
        Assert.That(node.Default![0], Is.EqualTo("a"));
        Assert.That(node.Default[1], Is.EqualTo("b"));
    }

    [Test]
    public void MultiChoice_EmptyDefault_MeansNothingChosen_AndIsNotNull()
    {
        MultiChoiceFieldNode node = new MultiChoiceFieldBuilder().Default().Build("tags", new BuildContext());

        Assert.That(node.Default, Is.Not.Null);
        Assert.That(node.Default, Is.Empty);
    }

    [Test]
    public void MultiChoice_NoDefaultCall_HasNullDefault()
    {
        Assert.That(new MultiChoiceFieldBuilder().Build("tags", new BuildContext()).Default, Is.Null);
    }

    [Test]
    public void MultiChoice_Default_IsCopied_SoChangingTheArrayDoesNotChangeTheField()
    {
        string[] values = { "a" };
        MultiChoiceFieldBuilder builder = new MultiChoiceFieldBuilder().Default(values);

        values[0] = "changed";

        Assert.That(builder.Build("tags", new BuildContext()).Default![0], Is.EqualTo("a"));
    }

    [Test]
    public void MultiChoice_StoresSelectionLimitsAndList()
    {
        MultiChoiceFieldNode node = new MultiChoiceFieldBuilder()
            .MinSelected(1)
            .MaxSelected(3)
            .AsList()
            .Optional()
            .Build("tags", new BuildContext());

        Assert.That(node.MinSelected, Is.EqualTo(1));
        Assert.That(node.MaxSelected, Is.EqualTo(3));
        Assert.That(node.AsList, Is.True);
        Assert.That(node.Required, Is.False);
    }

    [Test]
    public void MultiChoice_ZeroLimit_IsNotMistakenForNoLimit()
    {
        MultiChoiceFieldNode node = new MultiChoiceFieldBuilder().MinSelected(0).Build("tags", new BuildContext());
        MultiChoiceFieldNode none = new MultiChoiceFieldBuilder().Build("tags", new BuildContext());

        Assert.That(node.MinSelected, Is.EqualTo(0));
        Assert.That(none.MinSelected, Is.Null);
        Assert.That(none.MaxSelected, Is.Null);
        Assert.That(none.AsList, Is.False);
    }

    [TestCase("Default")]
    [TestCase("MinSelected")]
    [TestCase("MaxSelected")]
    [TestCase("AsList")]
    public void MultiChoice_SetTwice_ReportsTheSetter(string setter)
    {
        var builder = new MultiChoiceFieldBuilder();
        var context = new BuildContext();

        for (int times = 0; times < 2; times++)
        {
            switch (setter)
            {
                case "Default":
                    builder.Default("a");
                    break;
                case "MinSelected":
                    builder.MinSelected(1);
                    break;
                case "MaxSelected":
                    builder.MaxSelected(1);
                    break;
                default:
                    builder.AsList();
                    break;
            }
        }

        builder.Build("tags", context);

        AssertSetTwice(context, "tags", setter);
    }

    [Test]
    public void MultiChoice_RejectsNullArguments()
    {
        var builder = new MultiChoiceFieldBuilder();

        Assert.Throws<ArgumentNullException>(() => builder.Option(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => builder.Option("x", (string)null!));
        Assert.Throws<ArgumentNullException>(() => builder.Option("x", (Action<OptionBuilder>)null!));
        Assert.Throws<ArgumentNullException>(() => builder.Default((string[])null!));
        Assert.Throws<ArgumentNullException>(() => builder.Default("a", null!));
    }
}
