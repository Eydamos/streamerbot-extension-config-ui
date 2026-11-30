using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Builders.Fields;
using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Validation;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api.Builders.Support;

[TestFixture]
public class SupportTypeTests
{
    [Test]
    public void SetOnce_Starts_WithoutValueAndCount()
    {
        var value = new SetOnce<int>("Min");

        Assert.That(value.Name, Is.EqualTo("Min"));
        Assert.That(value.HasValue, Is.False);
        Assert.That(value.Count, Is.EqualTo(0));
    }

    [Test]
    public void SetOnce_CountsCalls_AndKeepsTheLastValue()
    {
        var value = new SetOnce<int>("Min");

        value.Set(1);
        value.Set(2);

        Assert.That(value.HasValue, Is.True);
        Assert.That(value.Count, Is.EqualTo(2));
        Assert.That(value.Value, Is.EqualTo(2));
    }

    [Test]
    public void TextRecorder_WithoutEntries_HasNoTextAndAnEmptyLocalizedText()
    {
        var recorder = new TextRecorder();

        Assert.That(recorder.HasEntries, Is.False);
        Assert.That(recorder.ToTextOrNull(), Is.Null);
        Assert.That(recorder.ToText().Entries, Is.Empty);
    }

    [Test]
    public void TextRecorder_NullCulture_MeansEnglish()
    {
        var recorder = new TextRecorder();

        recorder.Add(null, "Hello");

        Assert.That(recorder.ToText().Entries[0].Culture, Is.EqualTo("en"));
        Assert.That(recorder.ToTextOrNull(), Is.Not.Null);
    }

    [Test]
    public void TextRecorder_KeepsTheOrder_AndDuplicateLanguages()
    {
        var recorder = new TextRecorder();

        recorder.Add("de", "Hallo");
        recorder.Add(null, "Hello");
        recorder.Add("de", "Guten Tag");

        Assert.That(recorder.ToText().Entries, Has.Count.EqualTo(3));
        Assert.That(recorder.ToText().HasDuplicates, Is.True);
    }

    [Test]
    public void TextRecorder_RejectsNullText()
    {
        var recorder = new TextRecorder();

        Assert.Throws<ArgumentNullException>(() => recorder.Add("en", null!));
    }

    [Test]
    public void OptionBuilder_RecordsLabelsInSeveralLanguages()
    {
        var builder = new OptionBuilder();

        OptionBuilder returned = builder.Label("Fast").Label("de", "Schnell");

        Assert.That(returned, Is.SameAs(builder));
        Assert.That(builder.ToText().TryGet("en", out string english), Is.True);
        Assert.That(english, Is.EqualTo("Fast"));
        Assert.That(builder.ToText().TryGet("de", out string german), Is.True);
        Assert.That(german, Is.EqualTo("Schnell"));
    }

    [Test]
    public void OptionBuilder_RejectsNullArguments()
    {
        var builder = new OptionBuilder();

        Assert.Throws<ArgumentNullException>(() => builder.Label(null!));
        Assert.Throws<ArgumentNullException>(() => builder.Label(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => builder.Label("de", null!));
    }

    [Test]
    public void BuildContext_CollectsProblemsInOrder()
    {
        var context = new BuildContext();

        context.Add(ProblemCode.SetTwice, "a", "First.");
        context.Add(ProblemCode.KeyDuplicate, null, "Second.");

        Assert.That(context.Problems, Has.Count.EqualTo(2));
        Assert.That(context.Problems[0].Key, Is.EqualTo("a"));
        Assert.That(context.Problems[1].Code, Is.EqualTo(ProblemCode.KeyDuplicate));
    }

    [Test]
    public void BuildContext_ProblemsAreASnapshot()
    {
        var context = new BuildContext();
        System.Collections.Generic.IReadOnlyList<ConfigProblem> before = context.Problems;

        context.Add(ProblemCode.SetTwice, "a", "Later.");

        Assert.That(before, Is.Empty);
        Assert.That(context.Problems, Has.Count.EqualTo(1));
    }
}
