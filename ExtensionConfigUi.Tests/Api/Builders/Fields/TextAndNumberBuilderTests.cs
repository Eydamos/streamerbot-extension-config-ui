using System;
using ExtensionConfigUi.Api.Builders.Fields;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Api.Builders.BuilderTestHelper;

namespace ExtensionConfigUi.Tests.Api.Builders.Fields;

[TestFixture]
public class TextAndNumberBuilderTests
{
    [Test]
    public void Text_WithoutSettings_HasNoDefaultAndASingleLine()
    {
        TextFieldNode node = new TextFieldBuilder().Build("note", new BuildContext());

        Assert.That(node.Key, Is.EqualTo("note"));
        Assert.That(node.Default, Is.Null);
        Assert.That(node.MultilineLines, Is.Null);
    }

    [Test]
    public void Text_Default_IsTrimmed()
    {
        TextFieldNode node = new TextFieldBuilder().Default("  Hello  ").Build("note", new BuildContext());

        Assert.That(node.Default, Is.EqualTo("Hello"));
    }

    [Test]
    public void Text_DefaultOfOnlySpaces_BecomesEmpty_SoTheValidatorCanReportIt()
    {
        TextFieldNode node = new TextFieldBuilder().Default("   ").Build("note", new BuildContext());

        Assert.That(node.Default, Is.Empty);
    }

    [Test]
    public void Text_Multiline_StoresTheNumberOfLines()
    {
        TextFieldNode node = new TextFieldBuilder().Multiline(4).Build("note", new BuildContext());

        Assert.That(node.MultilineLines, Is.EqualTo(4));
    }

    [Test]
    public void Text_RejectsNullDefault()
    {
        Assert.Throws<ArgumentNullException>(() => new TextFieldBuilder().Default(null!));
    }

    [Test]
    public void Integer_StoresAllValues()
    {
        IntegerFieldNode node = new IntegerFieldBuilder()
            .Default(5)
            .Min(0)
            .Max(10)
            .Step(5)
            .NoSlider()
            .Build("count", new BuildContext());

        Assert.Multiple(() =>
        {
            Assert.That(node.Default, Is.EqualTo(5L));
            Assert.That(node.Min, Is.EqualTo(0L));
            Assert.That(node.Max, Is.EqualTo(10L));
            Assert.That(node.Step, Is.EqualTo(5L));
            Assert.That(node.NoSlider, Is.True);
            Assert.That(node.Required, Is.True);
        });
    }

    [Test]
    public void Integer_WithoutSettings_HasNoValues_AndAZeroIsNotMistakenForNoValue()
    {
        IntegerFieldNode empty = new IntegerFieldBuilder().Build("count", new BuildContext());
        IntegerFieldNode zero = new IntegerFieldBuilder().Default(0).Min(0).Build("count", new BuildContext());

        Assert.That(empty.Default, Is.Null);
        Assert.That(empty.Min, Is.Null);
        Assert.That(empty.Max, Is.Null);
        Assert.That(empty.Step, Is.Null);
        Assert.That(empty.NoSlider, Is.False);
        Assert.That(zero.Default, Is.EqualTo(0L));
        Assert.That(zero.Min, Is.EqualTo(0L));
    }

    [TestCase("Default")]
    [TestCase("Min")]
    [TestCase("Max")]
    [TestCase("Step")]
    [TestCase("NoSlider")]
    public void Integer_SetTwice_ReportsTheSetter(string setter)
    {
        var builder = new IntegerFieldBuilder();
        var context = new BuildContext();

        for (int times = 0; times < 2; times++)
        {
            switch (setter)
            {
                case "Default":
                    builder.Default(1);
                    break;
                case "Min":
                    builder.Min(1);
                    break;
                case "Max":
                    builder.Max(1);
                    break;
                case "Step":
                    builder.Step(1);
                    break;
                default:
                    builder.NoSlider();
                    break;
            }
        }

        builder.Build("count", context);

        AssertSetTwice(context, "count", setter);
    }

    [Test]
    public void Decimal_StoresAllValues_WithExactDecimals()
    {
        DecimalFieldNode node = new DecimalFieldBuilder()
            .Optional()
            .Default(0.5m)
            .Min(0m)
            .Max(1m)
            .Step(0.1m)
            .NoSlider()
            .Build("volume", new BuildContext());

        Assert.Multiple(() =>
        {
            Assert.That(node.Default, Is.EqualTo(0.5m));
            Assert.That(node.Min, Is.EqualTo(0m));
            Assert.That(node.Max, Is.EqualTo(1m));
            Assert.That(node.Step, Is.EqualTo(0.1m));
            Assert.That(node.NoSlider, Is.True);
            Assert.That(node.Required, Is.False);
        });
    }

    [Test]
    public void Decimal_WithoutSettings_HasNoValues()
    {
        DecimalFieldNode node = new DecimalFieldBuilder().Build("volume", new BuildContext());

        Assert.That(node.Default, Is.Null);
        Assert.That(node.Min, Is.Null);
        Assert.That(node.Max, Is.Null);
        Assert.That(node.Step, Is.Null);
        Assert.That(node.NoSlider, Is.False);
    }

    [TestCase("Default")]
    [TestCase("Min")]
    [TestCase("Max")]
    [TestCase("Step")]
    [TestCase("NoSlider")]
    public void Decimal_SetTwice_ReportsTheSetter(string setter)
    {
        var builder = new DecimalFieldBuilder();
        var context = new BuildContext();

        for (int times = 0; times < 2; times++)
        {
            switch (setter)
            {
                case "Default":
                    builder.Default(1m);
                    break;
                case "Min":
                    builder.Min(1m);
                    break;
                case "Max":
                    builder.Max(1m);
                    break;
                case "Step":
                    builder.Step(1m);
                    break;
                default:
                    builder.NoSlider();
                    break;
            }
        }

        builder.Build("volume", context);

        AssertSetTwice(context, "volume", setter);
    }

    [Test]
    public void SetTwice_KeepsTheLastValue()
    {
        IntegerFieldNode node = new IntegerFieldBuilder().Min(1).Min(7).Build("count", new BuildContext());

        Assert.That(node.Min, Is.EqualTo(7L));
    }
}
