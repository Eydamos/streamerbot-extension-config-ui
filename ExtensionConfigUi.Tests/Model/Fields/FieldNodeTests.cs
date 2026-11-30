using System;
using System.Collections.Generic;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;

namespace ExtensionConfigUi.Tests.Model.Fields;

[TestFixture]
public class FieldNodeTests
{
    [Test]
    public void Node_StoresTheKey_AndRejectsNull()
    {
        Assert.That(TextField("greeting").Key, Is.EqualTo("greeting"));
        Assert.Throws<ArgumentNullException>(() => new TextFieldNode(null!, Localized("x"), null, true, null, null));
    }

    [Test]
    public void FieldNode_StoresLabelHelpAndRequired_AndRejectsNullLabel()
    {
        LocalizedText label = Localized("Greeting");
        LocalizedText help = Localized("Shown to viewers.");

        var field = new TextFieldNode("greeting", label, help, false, null, null);

        Assert.That(field.Label, Is.SameAs(label));
        Assert.That(field.Help, Is.SameAs(help));
        Assert.That(field.Required, Is.False);
        Assert.Throws<ArgumentNullException>(() => new TextFieldNode("greeting", null!, null, true, null, null));
    }

    [Test]
    public void TextFieldNode_StoresDefaultAndMultilineLines()
    {
        var field = new TextFieldNode("note", Localized("Note"), null, true, "Hello", 4);

        Assert.That(field.Default, Is.EqualTo("Hello"));
        Assert.That(field.MultilineLines, Is.EqualTo(4));
        Assert.That(TextField("a").MultilineLines, Is.Null);
    }

    [Test]
    public void IntegerFieldNode_StoresDefaultRangeStepAndSliderFlag()
    {
        var field = new IntegerFieldNode("count", Localized("Count"), null, true, 5L, 0L, 10L, 5L, true);

        Assert.Multiple(() =>
        {
            Assert.That(field.Default, Is.EqualTo(5L));
            Assert.That(field.Min, Is.EqualTo(0L));
            Assert.That(field.Max, Is.EqualTo(10L));
            Assert.That(field.Step, Is.EqualTo(5L));
            Assert.That(field.NoSlider, Is.True);
        });
    }

    [Test]
    public void DecimalFieldNode_StoresDefaultRangeStepAndSliderFlag()
    {
        var field = new DecimalFieldNode("volume", Localized("Volume"), null, false, 0.5m, 0m, 1m, 0.1m, false);

        Assert.Multiple(() =>
        {
            Assert.That(field.Default, Is.EqualTo(0.5m));
            Assert.That(field.Min, Is.EqualTo(0m));
            Assert.That(field.Max, Is.EqualTo(1m));
            Assert.That(field.Step, Is.EqualTo(0.1m));
            Assert.That(field.NoSlider, Is.False);
            Assert.That(field.Required, Is.False);
        });
    }

    [Test]
    public void BoolFieldNode_IsAlwaysRequired_AndStoresDefaultAndCheckboxFlag()
    {
        var field = new BoolFieldNode("enabled", Localized("Enabled"), null, true, true);

        Assert.That(field.Required, Is.True);
        Assert.That(field.Default, Is.True);
        Assert.That(field.AsCheckbox, Is.True);
        Assert.That(Bool("x").Default, Is.False);
        Assert.That(Bool("x").AsCheckbox, Is.False);
    }

    [Test]
    public void ChoiceOption_StoresValueAndLabel_AndRejectsNull()
    {
        LocalizedText label = Localized("Fast");

        var option = new ChoiceOption("fast", label);

        Assert.That(option.Value, Is.EqualTo("fast"));
        Assert.That(option.Label, Is.SameAs(label));
        Assert.Throws<ArgumentNullException>(() => new ChoiceOption(null!, label));
        Assert.Throws<ArgumentNullException>(() => new ChoiceOption("fast", null!));
    }

    [Test]
    public void ChoiceFieldNode_StoresOptionsAndDefault_AndCopiesTheOptions()
    {
        var source = new List<ChoiceOption> { new("fast", Localized("Fast")) };

        var field = new ChoiceFieldNode("mode", Localized("Mode"), null, true, source, "fast");
        source.Add(new ChoiceOption("slow", Localized("Slow")));

        Assert.That(field.Options, Has.Count.EqualTo(1));
        Assert.That(field.Options[0].Value, Is.EqualTo("fast"));
        Assert.That(field.Default, Is.EqualTo("fast"));
        Assert.Throws<NotSupportedException>(() => ((IList<ChoiceOption>)field.Options).Clear());
    }

    [Test]
    public void MultiChoiceFieldNode_StoresEverything_AndCopiesOptionsAndDefault()
    {
        var options = new List<ChoiceOption> { new("a", Localized("A")), new("b", Localized("B")) };
        var defaults = new List<string> { "a" };

        var field = new MultiChoiceFieldNode("tags", Localized("Tags"), null, true, options, defaults, 1, 2, true);
        options.Clear();
        defaults.Add("b");

        Assert.That(field.Options, Has.Count.EqualTo(2));
        Assert.That(field.Default, Has.Count.EqualTo(1));
        Assert.That(field.Default![0], Is.EqualTo("a"));
        Assert.That(field.MinSelected, Is.EqualTo(1));
        Assert.That(field.MaxSelected, Is.EqualTo(2));
        Assert.That(field.AsList, Is.True);
        Assert.Throws<NotSupportedException>(() => ((IList<string>)field.Default!).Add("c"));
    }

    [Test]
    public void MultiChoiceFieldNode_WithoutDefault_HasNullDefault()
    {
        var field = new MultiChoiceFieldNode(
            "tags",
            Localized("Tags"),
            null,
            false,
            Array.Empty<ChoiceOption>(),
            null,
            null,
            null,
            false
        );

        Assert.That(field.Default, Is.Null);
        Assert.That(field.MinSelected, Is.Null);
        Assert.That(field.MaxSelected, Is.Null);
        Assert.That(field.AsList, Is.False);
    }

    [Test]
    public void TimeFieldNode_StoresDefaultMinAndMax()
    {
        var field = new TimeFieldNode(
            "start",
            Localized("Start"),
            null,
            true,
            TimeSpan.FromHours(18),
            TimeSpan.FromHours(8),
            TimeSpan.FromHours(23)
        );

        Assert.That(field.Default, Is.EqualTo(TimeSpan.FromHours(18)));
        Assert.That(field.Min, Is.EqualTo(TimeSpan.FromHours(8)));
        Assert.That(field.Max, Is.EqualTo(TimeSpan.FromHours(23)));
    }

    [Test]
    public void DateFieldNode_StoresDefaultMinAndMax()
    {
        var day = new DateTime(2026, 12, 24);

        var field = new DateFieldNode("day", Localized("Day"), null, false, day, day.AddDays(-1), day.AddDays(1));

        Assert.That(field.Default, Is.EqualTo(day));
        Assert.That(field.Min, Is.EqualTo(day.AddDays(-1)));
        Assert.That(field.Max, Is.EqualTo(day.AddDays(1)));
    }

    [Test]
    public void DateTimeFieldNode_StoresDefaultMinAndMax()
    {
        var moment = new DateTime(2026, 12, 24, 18, 30, 0);

        var field = new DateTimeFieldNode("at", Localized("At"), null, true, moment, null, moment.AddHours(1));

        Assert.That(field.Default, Is.EqualTo(moment));
        Assert.That(field.Min, Is.Null);
        Assert.That(field.Max, Is.EqualTo(moment.AddHours(1)));
    }

    [Test]
    public void DurationFieldNode_StoresDefaultMinMaxAndAllowDays()
    {
        var field = new DurationFieldNode(
            "left",
            Localized("Left"),
            null,
            true,
            TimeSpan.FromHours(1),
            null,
            TimeSpan.FromDays(7),
            true
        );

        Assert.That(field.Default, Is.EqualTo(TimeSpan.FromHours(1)));
        Assert.That(field.Min, Is.Null);
        Assert.That(field.Max, Is.EqualTo(TimeSpan.FromDays(7)));
        Assert.That(field.AllowDays, Is.True);
    }
}
