using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Json.Values;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Json.ValuesTestData;

namespace ExtensionConfigUi.Tests.Json.Values;

[TestFixture]
public class ValuesWriterTests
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

    private static JObject Written(ConfigValues values)
    {
        // Parsed like the library does it, so date strings stay strings.
        Assert.That(JsonParsing.TryParseObject(ValuesWriter.Write(values), out JObject obj, out _), Is.True);
        return obj;
    }

    [Test]
    public void Write_SmallConfig_IsCompactAndHasTheMetadataFirst()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "tiny")
            .Version("2.0.1")
            .Text("greeting", f => f.Label("Greeting").Default("Hello"))
            .Integer("count", f => f.Label("Count").Optional())
            .Build();

        string json = ValuesWriter.Write(ConfigValues.Defaults(definition.Description));

        Assert.That(
            json,
            Is.EqualTo(
                "{\"$format\":\"1.0.0\",\"$version\":\"2.0.1\",\"$author\":\"anna.tiny\",\"greeting\":\"Hello\",\"count\":null}"
            )
        );
    }

    [Test]
    public void Write_Defaults_HasMetadataThenAllFieldsInDefinitionOrder()
    {
        JObject obj = Written(ConfigValues.Defaults(ValuesTestData.Description));

        var expected = new List<string> { "$format", "$version", "$author" };
        expected.AddRange(ValuesTestData.Description.Fields().Select(field => field.Key));
        Assert.That(obj.Properties().Select(property => property.Name).ToList(), Is.EqualTo(expected));
        Assert.That((string?)obj["$author"], Is.EqualTo("anna.demo"));
        Assert.That((string?)obj["$version"], Is.EqualTo("1.2.0"));
    }

    [Test]
    public void Write_AllTypes_UsesTheDocumentedForms()
    {
        ConfigValues values = Create(
            ("count", 6L),
            ("volume", 0.3m),
            ("tags", new List<string> { "b", "a" }),
            ("plain", "two"),
            ("start", new TimeSpan(9, 5, 0)),
            ("day", new DateTime(2026, 3, 4)),
            ("when", new DateTime(2026, 3, 4, 7, 8, 0)),
            ("cooldown", new TimeSpan(1, 2, 0, 0)),
            ("enabled", false)
        );

        JObject obj = Written(values);

        Assert.That((long)obj["count"]!, Is.EqualTo(6L));
        Assert.That((decimal)obj["volume"]!, Is.EqualTo(0.3m));
        Assert.That((bool)obj["enabled"]!, Is.False);
        Assert.That((string?)obj["plain"], Is.EqualTo("two"));
        Assert.That(obj["tags"]!.Select(token => (string?)token), Is.EqualTo(Strs("a", "b")), "option order");
        Assert.That((string?)obj["start"], Is.EqualTo("09:05:00"));
        Assert.That((string?)obj["day"], Is.EqualTo("2026-03-04"));
        Assert.That((string?)obj["when"], Is.EqualTo("2026-03-04T07:08:00"));
        Assert.That((string?)obj["cooldown"], Is.EqualTo("1.02:00:00"));
    }

    [Test]
    public void Write_Text_IsTrimmedAndEmptyBecomesNull()
    {
        JObject obj = Written(Create(("greeting", "  Hi there \n"), ("note", "   "), ("nick", "")));

        Assert.That((string?)obj["greeting"], Is.EqualTo("Hi there"));
        Assert.That(obj["note"]!.Type, Is.EqualTo(JTokenType.Null));
        Assert.That(obj["nick"]!.Type, Is.EqualTo(JTokenType.Null));
    }

    [Test]
    public void Write_ChoiceText_IsNotTrimmed()
    {
        JObject obj = Written(Create(("mode", " fast ")));

        Assert.That((string?)obj["mode"], Is.EqualTo(" fast "));
    }

    [Test]
    public void Write_EmptyFields_AreNull()
    {
        JObject obj = Written(Create(("tags", null), ("count", null), ("when", null)));

        Assert.That(obj["tags"]!.Type, Is.EqualTo(JTokenType.Null));
        Assert.That(obj["count"]!.Type, Is.EqualTo(JTokenType.Null));
        Assert.That(obj["when"]!.Type, Is.EqualTo(JTokenType.Null));
    }

    [Test]
    public void Write_ChosenValueThatIsNoOption_Throws()
    {
        ConfigValues values = Create(("tags", new List<string> { "a", "zzz" }));

        Assert.Throws<InvalidOperationException>(() => ValuesWriter.Write(values));
    }

    [Test]
    public void Write_OnlyWritesTheKeysOfTheDescription()
    {
        string json = ValuesWriter.Write(ConfigValues.Defaults(ValuesTestData.Description));

        // A key of an older description (here: "removed") was never part of the values, so it is gone after saving.
        Assert.That(json, Does.Not.Contain("removed"));
    }

    [Test]
    public void Write_NullValues_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => ValuesWriter.Write(null!));
    }

    [Test]
    public void Write_IgnoresTheCurrentCulture()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            string json = ValuesWriter.Write(Create(("volume", 0.3m), ("start", new TimeSpan(9, 5, 0))));

            Assert.That(json, Does.Contain("\"volume\":0.3"));
            Assert.That(json, Does.Contain("\"start\":\"09:05:00\""));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Test]
    public void WriteThenRead_AllTypes_KeepsEveryValue()
    {
        ConfigValues values = Create(
            ("greeting", "Hi"),
            ("note", "n"),
            ("nick", null),
            ("count", 8L),
            ("volume", 0.7m),
            ("precise", 0.1234567890123456789m),
            ("enabled", false),
            ("mode", "slow"),
            ("plain", "one"),
            ("tags", new List<string> { "a", "c" }),
            ("extras", new List<string> { "y" }),
            ("start", new TimeSpan(9, 0, 0)),
            ("day", new DateTime(2026, 1, 2)),
            ("when", new DateTime(2026, 6, 7, 8, 9, 0)),
            ("cooldown", new TimeSpan(4, 5, 6)),
            ("g_on", false),
            ("g_text", "x")
        );

        ValuesReadResult result = ValuesReader.Read(ValuesWriter.Write(values), ValuesTestData.Description);

        Assert.That(result.Status, Is.EqualTo(ValuesReadStatus.Ok));
        ValuesTestData.AssertNoWarnings(result);
        foreach (string key in values.All.Keys)
        {
            if (values[key] is IReadOnlyList<string> list)
            {
                Assert.That((IReadOnlyList<string>)result.Values[key]!, Is.EqualTo(list), key);
            }
            else
            {
                Assert.That(result.Values[key], Is.EqualTo(values[key]), key);
            }
        }
    }

    [Test]
    public void WriteThenRead_Defaults_GivesTheDefaultsBack()
    {
        ValuesReadResult result = ValuesReader.Read(
            ValuesWriter.Write(ConfigValues.Defaults(ValuesTestData.Description)),
            ValuesTestData.Description
        );

        ValuesTestData.AssertNoWarnings(result);
        Assert.That(result.Values["greeting"], Is.EqualTo("Hello"));
        Assert.That(result.Values["extras"], Is.Null);
        Assert.That(result.Values["cooldown"], Is.EqualTo(TimeSpan.FromMinutes(5)));
    }
}
