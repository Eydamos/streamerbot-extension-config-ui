using System;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Model.Containers;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Json.ValuesTestData;

namespace ExtensionConfigUi.Tests.Json.Schema;

[TestFixture]
public class SchemaWriterTests
{
    private static JObject Written(ConfigDefinition definition)
    {
        // Parsed like the library does it, so date strings stay strings.
        Assert.That(
            JsonParsing.TryParseObject(SchemaWriter.Write(definition.Description), out JObject obj, out _),
            Is.True
        );
        return obj;
    }

    private static JObject Node(JObject schema, int index) => (JObject)schema["nodes"]![index]!;

    /// <summary>Writes a config with the one field that <paramref name="addField"/> adds, and returns the node of the field.</summary>
    private static JObject WrittenOnlyNode(Func<ConfigBuilder, ConfigBuilder> addField) =>
        Node(Written(addField(ConfigBuilder.Create("anna", "all")).Build()), 0);

    [Test]
    public void Write_SmallConfig_IsCompactWithTheMetadataFirst()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "tiny")
            .Version("1.2.0")
            .Title("Tiny")
            .Title("de", "Winzig")
            .RequireLibrary("1.0.0")
            .Decimal("volume", f =>
                f.Label("Volume")
                    .Label("de", "Lautstärke")
                    .Help("Playback volume")
                    .Min(0m)
                    .Max(1m)
                    .Step(0.1m)
                    .Default(0.5m)
            )
            .Choice("mode", f => f.Label("Mode").Optional().Option("fast", "Fast"))
            .Build();

        string json = SchemaWriter.Write(definition.Description);

        Assert.That(
            json,
            Is.EqualTo(
                "{\"$format\":\"1.0.0\",\"$version\":\"1.2.0\",\"$author\":\"anna.tiny\",\"name\":\"tiny\","
                    + "\"title\":{\"en\":\"Tiny\",\"de\":\"Winzig\"},\"requiredLibrary\":\"1.0.0\",\"nodes\":["
                    + "{\"key\":\"volume\",\"type\":\"decimal\",\"label\":{\"en\":\"Volume\",\"de\":\"Lautstärke\"},"
                    + "\"help\":{\"en\":\"Playback volume\"},\"required\":true,\"default\":0.5,\"min\":0.0,\"max\":1.0,"
                    + "\"step\":0.1},{\"key\":\"mode\",\"type\":\"choice\",\"label\":{\"en\":\"Mode\"},\"required\":false,"
                    + "\"options\":[{\"value\":\"fast\",\"label\":{\"en\":\"Fast\"}}]}]}"
            )
        );
    }

    [Test]
    public void Write_ConfigWithoutTitleAndLibrary_LeavesThemOut()
    {
        ConfigDefinition definition = ConfigBuilder.Create("anna", "plain").Text("a", f => f.Label("A")).Build();

        JObject schema = Written(definition);

        Assert.That(schema.ContainsKey("title"), Is.False);
        Assert.That(schema.ContainsKey("requiredLibrary"), Is.False);
        Assert.That((string?)schema["$version"], Is.EqualTo("1.0.0"), "the version defaults to 1.0.0");
    }

    [Test]
    public void Write_FieldWithNothingSet_HasOnlyKeyTypeLabelAndRequired()
    {
        ConfigDefinition definition = ConfigBuilder.Create("anna", "plain").Text("a", f => f.Label("A")).Build();

        JObject field = Node(Written(definition), 0);

        Assert.That(
            field.Properties().Select(property => property.Name),
            Is.EqualTo(Strs("key", "type", "label", "required"))
        );
        Assert.That((bool)field["required"]!, Is.True);
    }

    [Test]
    public void Write_Text_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder =>
            builder.Text("t", f => f.Label("T").Optional().Default("x").Multiline(3))
        );

        Assert.That((string?)node["type"], Is.EqualTo("text"));
        Assert.That((bool)node["required"]!, Is.False);
        Assert.That((string?)node["default"], Is.EqualTo("x"));
        Assert.That((int)node["lines"]!, Is.EqualTo(3));
    }

    [Test]
    public void Write_Integer_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder =>
            builder.Integer("i", f => f.Label("I").Min(-5).Max(5).Step(1).Default(2).NoSlider())
        );

        Assert.That((string?)node["type"], Is.EqualTo("integer"));
        Assert.That(
            new[] { (long)node["default"]!, (long)node["min"]!, (long)node["max"]!, (long)node["step"]! },
            Is.EqualTo(new long[] { 2, -5, 5, 1 })
        );
        Assert.That((bool)node["noSlider"]!, Is.True);
    }

    [Test]
    public void Write_Bool_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder => builder.Bool("b", f => f.Label("B").Default(true).AsCheckbox()));

        Assert.That((string?)node["type"], Is.EqualTo("bool"));
        Assert.That(node.ContainsKey("required"), Is.False, "a bool is always required");
        Assert.That((bool)node["default"]!, Is.True);
        Assert.That((bool)node["asCheckbox"]!, Is.True);
    }

    [Test]
    public void Write_Choice_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder =>
            builder.Choice("c", f => f.Label("C").Option("a", "A").Option("b", "B").Default("b"))
        );

        Assert.That((string?)node["type"], Is.EqualTo("choice"));
        Assert.That(node["options"]!.Select(option => (string?)option["value"]), Is.EqualTo(Strs("a", "b")));
        Assert.That((string?)node["options"]![1]!["label"]!["en"], Is.EqualTo("B"));
        Assert.That((string?)node["default"], Is.EqualTo("b"));
    }

    [Test]
    public void Write_MultiChoice_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder =>
            builder.MultiChoice("m", f =>
                f.Label("M").Optional().Option("a", "A").Option("b", "B").Default("a").MaxSelected(2).AsList()
            )
        );

        Assert.That((string?)node["type"], Is.EqualTo("multichoice"));
        Assert.That(node["default"]!.Select(token => (string?)token), Is.EqualTo(Strs("a")));
        Assert.That((int)node["maxSelected"]!, Is.EqualTo(2));
        Assert.That(node.ContainsKey("minSelected"), Is.False);
        Assert.That((bool)node["asList"]!, Is.True);
    }

    [Test]
    public void Write_Time_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder =>
            builder.Time("ti", f =>
                f.Label("Ti").Min(new TimeSpan(8, 0, 0)).Max(new TimeSpan(22, 30, 0)).Default(new TimeSpan(9, 5, 0))
            )
        );

        Assert.That((string?)node["type"], Is.EqualTo("time"));
        Assert.That((string?)node["default"], Is.EqualTo("09:05:00"));
        Assert.That((string?)node["min"], Is.EqualTo("08:00:00"));
        Assert.That((string?)node["max"], Is.EqualTo("22:30:00"));
    }

    [Test]
    public void Write_Date_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder =>
            builder.Date("da", f => f.Label("Da").Default(new DateTime(2026, 12, 24)).Min(new DateTime(2026, 1, 1)))
        );

        Assert.That((string?)node["type"], Is.EqualTo("date"));
        Assert.That((string?)node["default"], Is.EqualTo("2026-12-24"));
        Assert.That((string?)node["min"], Is.EqualTo("2026-01-01"));
        Assert.That(node.ContainsKey("max"), Is.False);
    }

    [Test]
    public void Write_DateTime_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder =>
            builder.DateTime("dt", f => f.Label("Dt").Optional().Default(new DateTime(2026, 12, 24, 18, 30, 0)))
        );

        Assert.That((string?)node["type"], Is.EqualTo("datetime"));
        Assert.That((string?)node["default"], Is.EqualTo("2026-12-24T18:30:00"));
    }

    [Test]
    public void Write_Duration_WritesItsProperties()
    {
        JObject node = WrittenOnlyNode(builder =>
            builder.Duration("du", f =>
                f.Label("Du").Default(new TimeSpan(1, 2, 0, 0)).Max(TimeSpan.FromDays(7)).AllowDays()
            )
        );

        Assert.That((string?)node["type"], Is.EqualTo("duration"));
        Assert.That((string?)node["default"], Is.EqualTo("1.02:00:00"));
        Assert.That((string?)node["max"], Is.EqualTo("7.00:00:00"));
        Assert.That((bool)node["allowDays"]!, Is.True);
    }

    [Test]
    public void Write_FalseFlagsAndEmptyOptionals_AreLeftOut()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "flags")
            .Bool("b", f => f.Label("B"))
            .Integer("i", f => f.Label("I").Optional())
            .Build();

        JObject schema = Written(definition);

        Assert.That(
            Node(schema, 0).Properties().Select(property => property.Name),
            Is.EqualTo(Strs("key", "type", "label"))
        );
        Assert.That(Node(schema, 1).ContainsKey("noSlider"), Is.False);
    }

    [TestCase(0, true, true)]
    [TestCase(1, true, false)]
    [TestCase(2, false, false)]
    public void Write_MultiChoiceDefault_DistinguishesNoDefaultFromNothingSelected(
        int variant,
        bool hasDefault,
        bool hasValues
    )
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "multi")
            .MultiChoice("m", f =>
            {
                f.Label("M").Optional().Option("a", "A").Option("b", "B");
                if (variant == 0)
                {
                    f.Default("a", "b");
                }
                else if (variant == 1)
                {
                    f.Default();
                }
            })
            .Build();

        JObject multi = Node(Written(definition), 0);

        Assert.That(multi.ContainsKey("default"), Is.EqualTo(hasDefault));
        if (hasDefault)
        {
            Assert.That(((JArray)multi["default"]!).Count > 0, Is.EqualTo(hasValues));
        }
    }

    [Test]
    public void Write_PagesAndGroups_WritesTheTree()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "tree")
            .Page("general", p =>
                p.Title("General")
                    .Icon("Settings")
                    .Group("chat", g =>
                        g.Title("Chat")
                            .Title("de", "Unterhaltung")
                            .Help("Chat options")
                            .Expanded()
                            .Switch("chat_on", true)
                            .Text("greeting", f => f.Label("Greeting"))
                    )
            )
            .Page("more", p =>
                p.Title("More").Page("sub", s => s.Title("Sub").Subtitle("Details").Bool("flag", f => f.Label("Flag")))
            )
            .Build();

        JObject schema = Written(definition);

        JObject general = Node(schema, 0);
        Assert.That((string?)general["type"], Is.EqualTo("page"));
        Assert.That((string?)general["icon"], Is.EqualTo("Settings"));
        Assert.That(general.ContainsKey("subtitle"), Is.False);
        var group = (JObject)general["children"]![0]!;
        Assert.That((string?)group["key"], Is.EqualTo("chat"));
        Assert.That((string?)group["type"], Is.EqualTo("group"));
        Assert.That((string?)group["title"]!["de"], Is.EqualTo("Unterhaltung"));
        Assert.That((string?)group["help"]!["en"], Is.EqualTo("Chat options"));
        Assert.That((bool)group["expanded"]!, Is.True);
        Assert.That((string?)group["switch"]!["key"], Is.EqualTo("chat_on"));
        Assert.That((bool)group["switch"]!["defaultOn"]!, Is.True);
        Assert.That(
            group["children"]!.Select(child => (string?)child["key"]),
            Is.EqualTo(Strs("greeting")),
            "the switch is not a child"
        );

        JObject more = Node(schema, 1);
        var sub = (JObject)more["children"]![0]!;
        Assert.That((string?)sub["subtitle"]!["en"], Is.EqualTo("Details"));
        Assert.That((string?)sub["children"]![0]!["type"], Is.EqualTo("bool"));
    }

    [Test]
    public void Write_GroupWithoutOptions_HasOnlyKeyTypeTitleAndChildren()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "tree")
            .Group("g", g => g.Title("G").Switch("g_on").Text("a", f => f.Label("A")))
            .Build();

        JObject group = Node(Written(definition), 0);

        Assert.That(
            group.Properties().Select(property => property.Name),
            Is.EqualTo(Strs("key", "type", "title", "switch", "children"))
        );
        Assert.That(((JObject)group["switch"]!).ContainsKey("defaultOn"), Is.False, "a switch that starts off");
    }

    [Test]
    public void Write_Texts_UseTheCanonicalCultureSpellingInTheOrderOfTheDescription()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "texts")
            .Text("a", f => f.Label("de_ch", "Hallo").Label("en", "Hello").Label("FR", "Salut"))
            .Build();

        var label = (JObject)Node(Written(definition), 0)["label"]!;

        Assert.That(label.Properties().Select(property => property.Name), Is.EqualTo(Strs("de-CH", "en", "fr")));
    }

    [Test]
    public void Write_IsDeterministic()
    {
        ConfigDescription description = Description;

        Assert.That(SchemaWriter.Write(description), Is.EqualTo(SchemaWriter.Write(description)));
    }

    [Test]
    public void Write_IgnoresTheCurrentCulture()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            string json = SchemaWriter.Write(Description);

            Assert.That(json, Does.Contain("\"step\":0.1"));
            Assert.That(json, Does.Contain("\"default\":\"18:30:00\""));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Test]
    public void Write_NullDescription_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => SchemaWriter.Write(null!));
    }
}
