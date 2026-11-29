using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json;
using ExtensionConfigUi.Model;
using ExtensionConfigUi.Validation;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Json.ValuesTestData;

namespace ExtensionConfigUi.Tests.Json;

[TestFixture]
public class SchemaReaderTests
{
    private static string Valid() => SchemaWriter.Write(Description);

    /// <summary>The valid schema with a change, for example removing or replacing a property.</summary>
    private static string With(Action<JObject> change)
    {
        Assert.That(JsonParsing.TryParseObject(Valid(), out JObject obj, out _), Is.True);
        change(obj);
        return obj.ToString(Formatting.None);
    }

    private static JObject NodeOf(JObject schema, string key) =>
        (JObject)schema.SelectToken("$..[?(@.key=='" + key + "')]")!;

    private static IEnumerable<TestCaseData> Examples() =>
        typeof(DescribingAConfig)
            .Assembly.GetTypes()
            .Where(type => type.IsPublic && type.IsAbstract && type.IsSealed)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.GetParameters().Length == 0 && method.ReturnType == typeof(ConfigDefinition))
            .Select(method =>
                new TestCaseData(method).SetName("RoundTrip_" + method.DeclaringType!.Name + "_" + method.Name)
            );

    [TestCaseSource(nameof(Examples))]
    public void Read_WhatTheWriterWrote_GivesTheSameDescriptionBack(MethodInfo example)
    {
        ConfigDescription original = ((ConfigDefinition)example.Invoke(null, null)!).Description;
        string json = SchemaWriter.Write(original);

        SchemaReadResult result = SchemaReader.Read(json);

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Ok), result.Message);
        Assert.That(ModelDump.Of(result.Description!), Is.EqualTo(ModelDump.Of(original)));
        Assert.That(SchemaWriter.Write(result.Description!), Is.EqualTo(json));
    }

    [Test]
    public void Read_ThePlanExampleWithEveryFieldType_GivesTheSameDescriptionBack()
    {
        SchemaReadResult result = SchemaReader.Read(Valid());

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Ok), result.Message);
        Assert.That(result.Message, Is.Empty);
        Assert.That(result.Problems, Is.Empty);
        Assert.That(ModelDump.Of(result.Description!), Is.EqualTo(ModelDump.Of(Description)));
    }

    [Test]
    public void Read_ConfigWithPagesTitleAndLibrary_GivesTheSameDescriptionBack()
    {
        ConfigDescription original = ConfigBuilder
            .Create("anna", "tree")
            .Version("3.1.4-beta.1")
            .RequireLibrary("1.0.0")
            .Title("Tree")
            .Title("de-ch", "Baum")
            .Page("general", p =>
                p.Title("General")
                    .Icon("Settings")
                    .Group("chat", g =>
                        g.Title("Chat").Help("Help").Expanded().Switch("chat_on", true).Text("hi", f => f.Label("Hi"))
                    )
            )
            .Page("more", p =>
                p.Title("More").Page("sub", s => s.Title("Sub").Subtitle("Details").Bool("flag", f => f.Label("Flag")))
            )
            .Build()
            .Description;

        SchemaReadResult result = SchemaReader.Read(SchemaWriter.Write(original));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Ok), result.Message);
        Assert.That(ModelDump.Of(result.Description!), Is.EqualTo(ModelDump.Of(original)));
    }

    [Test]
    public void Read_GroupSwitch_HasTheGroupTitleAsLabel()
    {
        var group = (GroupNode)SchemaReader.Read(Valid()).Description!.FindByKey("g")!;

        Assert.That(group.Switch!.Key, Is.EqualTo("g_on"));
        Assert.That(group.Switch.Label, Is.SameAs(group.Title));
        Assert.That(group.Switch.Required, Is.True);
        Assert.That(group.Switch.Default, Is.True);
    }

    [TestCase(null, Description = "null")]
    [TestCase("")]
    [TestCase("nope")]
    [TestCase("[]")]
    [TestCase("{\"$format\":\"1.0.0\",\"$format\":\"1.0.0\"}", Description = "duplicate key")]
    public void Read_NoJsonObject_IsUnreadable(string? text)
    {
        SchemaReadResult result = SchemaReader.Read(text);

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable));
        Assert.That(result.Description, Is.Null);
        Assert.That(result.Message, Is.Not.Empty);
    }

    [Test]
    public void Read_NewerMajorFormat_IsNotRead()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj["$format"] = "2.0.0"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.NewerFormat));
        Assert.That(result.Description, Is.Null);
    }

    [Test]
    public void Read_NewerMajorFormat_IsNotReadEvenIfTheRestIsUnknown()
    {
        SchemaReadResult result = SchemaReader.Read("{\"$format\":\"9.0.0\",\"something\":{\"new\":true}}");

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.NewerFormat));
    }

    [Test]
    public void Read_NewerMinorFormat_IsReadWhenNothingIsUnknown()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj["$format"] = "1.9.0"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Ok), result.Message);
    }

    [TestCase(null, Description = "missing")]
    [TestCase("")]
    [TestCase("nope")]
    [TestCase("0.9.0", Description = "older major")]
    [TestCase(5, Description = "a number")]
    public void Read_FormatMissingOrNotUsable_IsUnreadable(object? format)
    {
        SchemaReadResult result = SchemaReader.Read(
            With(obj =>
            {
                if (format is null)
                {
                    obj.Remove("$format");
                }
                else
                {
                    obj["$format"] = new JValue(format);
                }
            })
        );

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable));
        Assert.That(result.Message, Does.Contain("$format"));
    }

    [TestCase("$version")]
    [TestCase("$author")]
    [TestCase("name")]
    [TestCase("nodes")]
    public void Read_MissingPart_IsUnreadableAndNamesIt(string property)
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj.Remove(property)));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable));
        Assert.That(result.Message, Does.Contain("'" + property + "' is missing"));
    }

    [Test]
    public void Read_VersionThatIsNoSemanticVersion_IsUnreadable()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj["$version"] = "1.2"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable));
        Assert.That(result.Message, Does.Contain("$version"));
    }

    [Test]
    public void Read_RequiredLibraryThatIsNoSemanticVersion_IsUnreadable()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj["requiredLibrary"] = "latest"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable));
        Assert.That(result.Message, Does.Contain("requiredLibrary"));
    }

    [TestCase("$author", "anna.other", Description = "author with another config name")]
    [TestCase("$author", "demo", Description = "no author name")]
    [TestCase("$author", "anna.demo.x")]
    public void Read_AuthorThatDoesNotMatchTheName_IsInvalid(string property, string value)
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj[property] = value));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Message, Does.Contain("$author"));
    }

    [TestCase("Bad", "NameInvalid")]
    [TestCase("1abc", "NameInvalid")]
    [TestCase("demo_schema", "NameReservedSuffix")]
    [TestCase("demo_backup", "NameReservedSuffix")]
    public void Read_NameThatBreaksTheNamingRules_IsInvalid(string name, string code)
    {
        SchemaReadResult result = SchemaReader.Read(
            With(obj =>
            {
                obj["name"] = name;
                obj["$author"] = "anna." + name;
            })
        );

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Problems.Select(problem => problem.Code.ToString()), Is.EqualTo(new List<string> { code }));
    }

    [Test]
    public void Read_AuthorNameThatBreaksTheNamingRules_IsInvalid()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj["$author"] = "Anna.demo"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(
            result.Problems.Select(problem => problem.Code),
            Is.EqualTo(new List<ProblemCode> { ProblemCode.AuthorInvalid })
        );
    }

    [Test]
    public void Read_KeyThatBreaksTheNamingRules_IsInvalid()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "count")["key"] = "Count"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(
            result.Problems.Select(problem => problem.Code),
            Is.EqualTo(new List<ProblemCode> { ProblemCode.KeyInvalid })
        );
    }

    [Test]
    public void Read_SwitchKeyThatBreaksTheNamingRules_IsInvalid()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "g")["switch"]!["key"] = "G On"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(
            result.Problems.Select(problem => problem.Code),
            Is.EqualTo(new List<ProblemCode> { ProblemCode.KeyInvalid })
        );
    }

    [Test]
    public void Read_UnknownRootProperty_IsInvalid()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj["extra"] = 1));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Message, Does.Contain("schema.extra").And.Contain("unknown property"));
    }

    [Test]
    public void Read_UnknownType_IsInvalidAndNamesTheNode()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "count")["type"] = "slider"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Message, Does.Contain("type 'slider'").And.Contain("nodes["));
    }

    [Test]
    public void Read_TypeInTheWrongCase_IsUnknown()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "count")["type"] = "Integer"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
    }

    [TestCase("count", "unit")]
    [TestCase("greeting", "color")]
    [TestCase("g", "icon")]
    [TestCase("enabled", "required", Description = "a bool has no required")]
    public void Read_UnknownProperty_IsInvalid(string key, string property)
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, key)[property] = true));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Message, Does.Contain("." + property + ": unknown property"));
    }

    [Test]
    public void Read_UnknownPropertyOfASwitchOrOption_IsInvalid()
    {
        Assert.That(
            SchemaReader.Read(With(obj => NodeOf(obj, "g")["switch"]!["extra"] = 1)).Status,
            Is.EqualTo(SchemaReadStatus.Invalid)
        );
        Assert.That(
            SchemaReader.Read(With(obj => NodeOf(obj, "mode")["options"]![0]!["extra"] = 1)).Status,
            Is.EqualTo(SchemaReadStatus.Invalid)
        );
    }

    [Test]
    public void Read_UnknownTypeOrPropertyInANewerMinorFormat_SaysToUpdateTheLibrary()
    {
        SchemaReadResult unknownType = SchemaReader.Read(
            With(obj =>
            {
                obj["$format"] = "1.3.0";
                NodeOf(obj, "count")["type"] = "slider";
            })
        );
        SchemaReadResult unknownProperty = SchemaReader.Read(
            With(obj =>
            {
                obj["$format"] = "1.3.0";
                obj["extra"] = 1;
            })
        );

        Assert.That(unknownType.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(unknownType.Message, Does.Contain("newer format version").And.Contain("ExtensionConfigUi.dll"));
        Assert.That(unknownProperty.Message, Does.Contain("newer format version"));
    }

    [Test]
    public void Read_UnknownTypeInTheCurrentFormat_DoesNotBlameTheLibraryVersion()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "count")["type"] = "slider"));

        Assert.That(result.Message, Does.Not.Contain("newer format version"));
    }

    [TestCase("count", "label", "\"Count\"", "nodes[", ".label", Description = "label is a text instead of an object")]
    [TestCase(
        "count",
        "label",
        "{\"en\":5}",
        ".label.en",
        "must be a text",
        Description = "text in a language is a number"
    )]
    [TestCase("count", "default", "\"x\"", ".default", "whole number")]
    [TestCase("count", "default", "2.5", ".default", "whole number", Description = "a fraction for an integer")]
    [TestCase("count", "min", "true", ".min", "whole number")]
    [TestCase("count", "required", "\"yes\"", ".required", "true or false")]
    [TestCase("count", "noSlider", "1", ".noSlider", "true or false")]
    [TestCase("volume", "step", "\"x\"", ".step", "a number")]
    [TestCase("greeting", "default", "5", ".default", "a text")]
    [TestCase("greeting", "lines", "\"3\"", ".lines", "whole number")]
    [TestCase("greeting", "lines", "99999999999", ".lines", "smaller whole number")]
    [TestCase("start", "default", "\"25:00:00\"", ".default", "a time such as 18:30:00")]
    [TestCase("day", "min", "\"24.12.2026\"", ".min", "a date such as 2026-12-24")]
    [TestCase("when", "max", "\"2026-12-24\"", ".max", "a date and time")]
    [TestCase("cooldown", "default", "\"-00:05:00\"", ".default", "a duration such as 01:30:00")]
    [TestCase("tags", "options", "{}", ".options", "a list")]
    [TestCase("tags", "default", "\"a\"", ".default", "a list")]
    [TestCase("tags", "default", "[1]", ".default[0]", "must be a text")]
    [TestCase("g", "switch", "\"g_on\"", ".switch", "an object")]
    [TestCase("g", "children", "{}", ".children", "a list")]
    [TestCase("g", "expanded", "\"yes\"", ".expanded", "true or false")]
    public void Read_PropertyWithTheWrongForm_IsUnreadableAndNamesTheProperty(
        string key,
        string property,
        string json,
        string pathPart,
        string messagePart
    )
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, key)[property] = JToken.Parse(json)));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable), result.Message);
        Assert.That(result.Message, Does.Contain(pathPart));
        if (messagePart != "nodes[")
        {
            Assert.That(result.Message, Does.Contain(messagePart));
        }
    }

    [Test]
    public void Read_MessageHasThePathOfNestedParts()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "g_text")["default"] = 5));

        Assert.That(result.Message, Does.Contain("nodes[").And.Contain(".children[").And.Contain(".default"));
    }

    [Test]
    public void Read_NodeThatIsNoObject_IsUnreadable()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => ((JArray)obj["nodes"]!)[0] = "text"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable));
        Assert.That(result.Message, Does.Contain("nodes[0]: must be an object"));
    }

    [Test]
    public void Read_OptionThatIsNoObject_IsUnreadable()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => ((JArray)NodeOf(obj, "mode")["options"]!)[0] = "fast"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable));
        Assert.That(result.Message, Does.Contain(".options[0]: must be an object"));
    }

    [TestCase("key")]
    [TestCase("type")]
    [TestCase("label")]
    public void Read_FieldWithoutAPart_IsUnreadable(string property)
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "count").Remove(property)));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Unreadable));
        Assert.That(result.Message, Does.Contain("'" + property + "' is missing"));
    }

    [Test]
    public void Read_OptionWithoutValueOrLabel_IsUnreadable()
    {
        Assert.That(
            SchemaReader.Read(With(obj => ((JObject)NodeOf(obj, "mode")["options"]![0]!).Remove("value"))).Message,
            Does.Contain("'value' is missing")
        );
        Assert.That(
            SchemaReader.Read(With(obj => ((JObject)NodeOf(obj, "mode")["options"]![0]!).Remove("label"))).Message,
            Does.Contain("'label' is missing")
        );
    }

    [Test]
    public void Read_PageAndGroupWithoutTitleOrChildren_AreUnreadable()
    {
        Assert.That(
            SchemaReader.Read(With(obj => NodeOf(obj, "g").Remove("title"))).Message,
            Does.Contain("'title' is missing")
        );
        Assert.That(
            SchemaReader.Read(With(obj => NodeOf(obj, "g").Remove("children"))).Message,
            Does.Contain("'children' is missing")
        );
    }

    [Test]
    public void Read_MissingRequired_MeansRequired()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "note").Remove("required")));

        Assert.That(((FieldNode)result.Description!.FindByKey("note")!).Required, Is.True);
    }

    [Test]
    public void Read_GroupWithAPageInside_IsInvalid()
    {
        SchemaReadResult result = SchemaReader.Read(
            With(obj =>
                ((JArray)NodeOf(obj, "g")["children"]!).Add(
                    JObject.Parse("{\"key\":\"p\",\"type\":\"page\",\"title\":{\"en\":\"P\"},\"children\":[]}")
                )
            )
        );

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Message, Does.Contain("a group can only contain fields"));
    }

    [Test]
    public void Read_RuleViolation_IsInvalidWithTheProblems()
    {
        SchemaReadResult result = SchemaReader.Read(
            With(obj => NodeOf(obj, "greeting")["label"] = JObject.Parse("{\"de\":\"Hallo\"}"))
        );

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Description, Is.Null);
        Assert.That(
            result.Problems.Select(problem => problem.Code),
            Is.EqualTo(new List<ProblemCode> { ProblemCode.TextEnglishMissing })
        );
        Assert.That(result.Problems[0].Key, Is.EqualTo("greeting"));
        Assert.That(result.Message, Does.Contain("[greeting]"));
    }

    [Test]
    public void Read_SeveralRuleViolations_AreCollected()
    {
        SchemaReadResult result = SchemaReader.Read(
            With(obj =>
            {
                NodeOf(obj, "count")["min"] = 20;
                NodeOf(obj, "volume")["step"] = 0;
                NodeOf(obj, "mode")["default"] = "unknown";
            })
        );

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(
            result.Problems.Select(problem => problem.Code),
            Is.SupersetOf(
                new List<ProblemCode>
                {
                    ProblemCode.RangeInvalid,
                    ProblemCode.StepInvalid,
                    ProblemCode.DefaultNotAnOption,
                }
            )
        );
        Assert.That(result.Message, Does.Contain(result.Problems.Count + " rule(s)"));
    }

    [Test]
    public void Read_DuplicateKey_IsInvalid()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "count")["key"] = "greeting"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Problems.Select(problem => problem.Code), Does.Contain(ProblemCode.KeyDuplicate));
    }

    [Test]
    public void Read_PageMixedWithFields_IsInvalid()
    {
        SchemaReadResult result = SchemaReader.Read(
            With(obj =>
                ((JArray)obj["nodes"]!).Add(
                    JObject.Parse("{\"key\":\"p\",\"type\":\"page\",\"title\":{\"en\":\"P\"},\"children\":[]}")
                )
            )
        );

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(result.Problems.Select(problem => problem.Code), Does.Contain(ProblemCode.RootMixedContent));
    }

    [Test]
    public void Read_NoNodes_IsInvalid()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => obj["nodes"] = new JArray()));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(
            result.Problems.Select(problem => problem.Code),
            Is.EqualTo(new List<ProblemCode> { ProblemCode.ConfigEmpty })
        );
    }

    [Test]
    public void Read_TimeWithSeconds_IsInvalidBecauseOfTheMinutePrecisionRule()
    {
        SchemaReadResult result = SchemaReader.Read(With(obj => NodeOf(obj, "start")["default"] = "18:30:30"));

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Invalid));
        Assert.That(
            result.Problems.Select(problem => problem.Code),
            Is.EqualTo(new List<ProblemCode> { ProblemCode.TimeNotMinutePrecise })
        );
    }

    [TestCase("{\"$format\":\"1.0.0\"}")]
    [TestCase("{\"$format\":\"1.0.0\",\"$version\":\"1.0.0\",\"$author\":\"a.b\",\"name\":\"b\",\"nodes\":[{}]}")]
    [TestCase("{\"$format\":\"1.0.0\",\"$version\":\"1.0.0\",\"$author\":\"a.b\",\"name\":\"b\",\"nodes\":[null]}")]
    [TestCase("{\"$format\":\"1.0.0\",\"$version\":\"1.0.0\",\"$author\":5,\"name\":\"b\",\"nodes\":[]}")]
    [TestCase(
        "{\"$format\":\"1.0.0\",\"$version\":\"1.0.0\",\"$author\":\"a.b\",\"name\":\"b\",\"title\":\"x\",\"nodes\":[]}"
    )]
    public void Read_Garbage_NeverThrows(string text)
    {
        SchemaReadResult result = SchemaReader.Read(text);

        Assert.That(result.Status, Is.Not.EqualTo(SchemaReadStatus.Ok));
        Assert.That(result.Message, Is.Not.Empty);
    }
}
