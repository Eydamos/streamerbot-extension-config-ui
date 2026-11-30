using System;
using System.Collections.Generic;
using ExtensionConfigUi.Json.Values;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Json.ValuesTestData;

namespace ExtensionConfigUi.Tests.Json.Values;

[TestFixture]
public class ConfigValuesTests
{
    private static ConfigValues Create(params (string Key, object? Value)[] values)
    {
        var pairs = new List<KeyValuePair<string, object?>>();
        foreach ((string key, object? value) in values)
        {
            pairs.Add(new KeyValuePair<string, object?>(key, value));
        }

        return new ConfigValues(ValuesTestData.Description, pairs);
    }

    [Test]
    public void Defaults_HaveEveryFieldAtItsDefault()
    {
        var values = ConfigValues.Defaults(ValuesTestData.Description);

        Assert.That(values["greeting"], Is.EqualTo("Hello"));
        Assert.That(values["note"], Is.Null);
        Assert.That(values["nick"], Is.EqualTo("Bob"));
        Assert.That(values["count"], Is.EqualTo(4L));
        Assert.That(values["volume"], Is.EqualTo(0.5m));
        Assert.That(values["precise"], Is.Null);
        Assert.That(values["enabled"], Is.EqualTo(true));
        Assert.That(values["mode"], Is.EqualTo("fast"));
        Assert.That(values["plain"], Is.Null);
        Assert.That((IReadOnlyList<string>)values["tags"]!, Is.EqualTo(Strs("a")));
        Assert.That(values["extras"], Is.Null, "an empty default means nothing is preselected");
        Assert.That(values["start"], Is.EqualTo(new TimeSpan(18, 30, 0)));
        Assert.That(values["day"], Is.EqualTo(new DateTime(2026, 12, 24)));
        Assert.That(values["when"], Is.Null);
        Assert.That(values["cooldown"], Is.EqualTo(TimeSpan.FromMinutes(5)));
        Assert.That(values["g_on"], Is.EqualTo(true), "the switch of a group is a value too");
        Assert.That(values["g_text"], Is.Null);
        Assert.That(values.All, Has.Count.EqualTo(ValuesTestData.Description.Fields().Count));
    }

    [Test]
    public void Constructor_AppliesTheGivenValuesAndKeepsTheDefaultsForTheRest()
    {
        ConfigValues values = Create(("count", 6L), ("note", "hi"));

        Assert.That(values["count"], Is.EqualTo(6L));
        Assert.That(values["note"], Is.EqualTo("hi"));
        Assert.That(values["greeting"], Is.EqualTo("Hello"));
    }

    [Test]
    public void Constructor_NullValue_EmptiesTheField()
    {
        Assert.That(Create(("nick", null))["nick"], Is.Null);
    }

    [Test]
    public void Constructor_DateValue_DropsTheTimePart()
    {
        ConfigValues values = Create(("day", new DateTime(2026, 5, 6, 13, 14, 15)));

        Assert.That(values["day"], Is.EqualTo(new DateTime(2026, 5, 6)));
    }

    [Test]
    public void Constructor_EmptyList_IsAnEmptyField()
    {
        Assert.That(Create(("tags", new List<string>()))["tags"], Is.Null);
    }

    [Test]
    public void Constructor_List_IsCopied()
    {
        var source = new List<string> { "a" };
        ConfigValues values = Create(("tags", source));
        source.Add("b");

        Assert.That((IReadOnlyList<string>)values["tags"]!, Is.EqualTo(Strs("a")));
    }

    [Test]
    public void Constructor_KeyThatIsNoField_Throws()
    {
        Assert.Throws<ArgumentException>(() => Create(("nope", 1L)));
        Assert.Throws<ArgumentException>(() => Create(("g", 1L)), "a group is no field");
    }

    [TestCase("count", 4, Description = "int instead of long")]
    [TestCase("count", "4")]
    [TestCase("volume", 0.5, Description = "double instead of decimal")]
    [TestCase("greeting", 5)]
    [TestCase("mode", 5)]
    [TestCase("enabled", "true")]
    [TestCase("tags", "a")]
    [TestCase("start", "18:30:00")]
    [TestCase("cooldown", 5)]
    [TestCase("day", "2026-12-24")]
    [TestCase("when", 5)]
    public void Constructor_ValueOfTheWrongType_Throws(string key, object value)
    {
        Assert.Throws<ArgumentException>(() => Create((key, value)));
    }

    [Test]
    public void Constructor_NullForABool_Throws()
    {
        Assert.Throws<ArgumentException>(() => Create(("enabled", null)));
    }

    [Test]
    public void Indexer_UnknownKey_Throws()
    {
        Assert.Throws<ArgumentException>(() => _ = ConfigValues.Defaults(ValuesTestData.Description)["nope"]);
    }

    [Test]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new ConfigValues(null!, new Dictionary<string, object?>()));
        Assert.Throws<ArgumentNullException>(() => new ConfigValues(ValuesTestData.Description, null!));
        Assert.Throws<ArgumentNullException>(() => _ = ConfigValues.Defaults(ValuesTestData.Description)[null!]);
    }
}
