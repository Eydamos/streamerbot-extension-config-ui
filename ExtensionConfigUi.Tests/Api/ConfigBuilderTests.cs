using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Builders.Containers;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Api.ConfigBuilderTestHelper;

namespace ExtensionConfigUi.Tests.Api;

[TestFixture]
public class ConfigBuilderTests
{
    private static ConfigBuilder Minimal() =>
        ConfigBuilder.Create("anna", "demo").Text("greeting", field => field.Label("Greeting"));

    [Test]
    public void Build_Minimal_HasOwnerIdAndTheDefaults()
    {
        ConfigDefinition definition = Minimal().Build();

        ConfigDescription description = definition.Description;
        Assert.That(description.OwnerId, Is.EqualTo("anna.demo"));
        Assert.That(description.Version.ToString(), Is.EqualTo("1.0.0"));
        Assert.That(description.Title, Is.Null);
        Assert.That(description.RequiredLibrary, Is.Null);
        Assert.That(definition.ToString(), Is.EqualTo("anna.demo"));
    }

    [Test]
    public void Title_Overloads_AddEnglishAndOtherLanguages()
    {
        ConfigDescription description = Minimal().Title("Subathon").Title("de", "Subathon-Timer").Build().Description;

        Assert.That(description.Title!.Entries, Has.Count.EqualTo(2));
        Assert.That(description.Title.TryGet("en", out string english), Is.True);
        Assert.That(english, Is.EqualTo("Subathon"));
        Assert.That(description.Title.TryGet("de", out string german), Is.True);
        Assert.That(german, Is.EqualTo("Subathon-Timer"));
    }

    [Test]
    public void Version_AndRequireLibrary_AreStored()
    {
        ConfigDescription description = Minimal().Version("1.2.0-beta.1").RequireLibrary("1.0.0").Build().Description;

        Assert.That(description.Version.ToString(), Is.EqualTo("1.2.0-beta.1"));
        Assert.That(description.RequiredLibrary!.ToString(), Is.EqualTo("1.0.0"));
    }

    [Test]
    public void Version_Invalid_ThrowsVersionInvalidForTheConfig()
    {
        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() =>
            Minimal().Version("1.2").Build()
        );

        AssertSingleProblem(exception!, ProblemCode.VersionInvalid, null);
        Assert.That(exception!.Problems[0].Message, Does.Contain("'1.2'"));
    }

    [Test]
    public void RequireLibrary_Invalid_ThrowsRequiredLibraryInvalid()
    {
        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() =>
            Minimal().RequireLibrary("v1").Build()
        );

        AssertSingleProblem(exception!, ProblemCode.RequiredLibraryInvalid, null);
    }

    [Test]
    public void Version_SetTwice_ThrowsSetTwice()
    {
        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() =>
            Minimal().Version("1.0.0").Version("2.0.0").Build()
        );

        AssertSingleProblem(exception!, ProblemCode.SetTwice, null);
        Assert.That(exception!.Problems[0].Message, Does.Contain("'Version'"));
    }

    [Test]
    public void RequireLibrary_SetTwice_ThrowsSetTwice()
    {
        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() =>
            Minimal().RequireLibrary("1.0.0").RequireLibrary("1.1.0").Build()
        );

        AssertSingleProblem(exception!, ProblemCode.SetTwice, null);
        Assert.That(exception!.Problems[0].Message, Does.Contain("'RequireLibrary'"));
    }

    [Test]
    public void TitleVersionAndRequireLibrary_RejectNull()
    {
        var builder = ConfigBuilder.Create("anna", "demo");

        Assert.Throws<ArgumentNullException>(() => builder.Title(null!));
        Assert.Throws<ArgumentNullException>(() => builder.Title(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => builder.Title("de", null!));
        Assert.Throws<ArgumentNullException>(() => builder.Version(null!));
        Assert.Throws<ArgumentNullException>(() => builder.RequireLibrary(null!));
    }

    [Test]
    public void Build_CollectsAllProblemsInOneException()
    {
        ConfigBuilder builder = ConfigBuilder
            .Create("anna", "demo")
            .Version("nope")
            .RequireLibrary("also nope")
            .Text("greeting", field => field.Label("Greeting").Default("a").Default("b"));

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => builder.Build());

        Assert.That(exception!.Problems, Has.Count.EqualTo(3));
        AssertHasProblem(exception, ProblemCode.SetTwice, "greeting");
        AssertHasProblem(exception, ProblemCode.VersionInvalid, null);
        AssertHasProblem(exception, ProblemCode.RequiredLibraryInvalid, null);
    }

    [Test]
    public void Build_ReportsTheProblemsOfFieldsPagesAndGroupsInDefinitionOrder()
    {
        ConfigBuilder builder = ConfigBuilder
            .Create("anna", "demo")
            .Page("first", page =>
                page.Title("First")
                    .Icon("A")
                    .Icon("B")
                    .Group("grp", group =>
                        group.Title("G").Expanded().Expanded().Text("t", f => f.Label("T").Optional().Optional())
                    )
            );

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => builder.Build());

        string[] keys = exception!.Problems.Select(problem => problem.Key!).ToArray();
        Assert.That(keys, Has.Length.EqualTo(3));
        Assert.That(keys, Is.EquivalentTo(new List<string> { "first", "grp", "t" }));
    }

    [Test]
    public void Build_WithoutAnyContent_ThrowsConfigEmpty()
    {
        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() =>
            ConfigBuilder.Create("anna", "demo").Build()
        );

        AssertSingleProblem(exception!, ProblemCode.ConfigEmpty, null);
    }

    [Test]
    public void Build_RunsTheValidator_SoAFieldWithoutALabelIsRejected()
    {
        ConfigBuilder builder = ConfigBuilder.Create("anna", "demo").Text("greeting", field => { });

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => builder.Build());

        AssertSingleProblem(exception!, ProblemCode.TextEnglishMissing, "greeting");
    }

    [Test]
    public void Build_PagesNextToFields_ThrowsRootMixedContent()
    {
        ConfigBuilder builder = ConfigBuilder
            .Create("anna", "demo")
            .Page("p", page => page.Title("P").Bool("a", field => field.Label("A")))
            .Bool("b", field => field.Label("B"));

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => builder.Build());

        AssertSingleProblem(exception!, ProblemCode.RootMixedContent, null);
    }

    [Test]
    public void Build_DuplicateKeys_ThrowsKeyDuplicate()
    {
        ConfigBuilder builder = ConfigBuilder
            .Create("anna", "demo")
            .Bool("same", field => field.Label("A"))
            .Integer("same", field => field.Label("B"));

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => builder.Build());

        AssertSingleProblem(exception!, ProblemCode.KeyDuplicate, "same");
    }

    [Test]
    public void Build_ProblemsOfTheBuilderAndOfTheValidator_ComeTogether_BuilderProblemsFirst()
    {
        ConfigBuilder builder = ConfigBuilder
            .Create("anna", "demo")
            .Version("nope")
            .Text("greeting", field => field.Default("a").Default("b"));

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => builder.Build());

        ProblemCode[] codes = exception!.Problems.Select(problem => problem.Code).ToArray();
        Assert.That(codes, Has.Length.EqualTo(3));
        Assert.That(codes[0], Is.EqualTo(ProblemCode.SetTwice));
        Assert.That(codes[1], Is.EqualTo(ProblemCode.VersionInvalid));
        Assert.That(codes[2], Is.EqualTo(ProblemCode.TextEnglishMissing));
    }

    [Test]
    public void Build_PreservesTheDefinitionOrder()
    {
        ConfigDescription description = ConfigBuilder
            .Create("anna", "demo")
            .Text("c", field => field.Label("C"))
            .Bool("a", field => field.Label("A"))
            .Integer("b", field => field.Label("B"))
            .Build()
            .Description;

        AssertKeys(description.Root.Select(node => node.Key), "c", "a", "b");
    }

    [Test]
    public void Build_CanBeCalledTwice_AndTheBuilderCanBeUsedAfterwards()
    {
        ConfigBuilder builder = Minimal();

        ConfigDefinition first = builder.Build();
        builder.Bool("extra", field => field.Label("Extra"));
        ConfigDefinition second = builder.Build();

        Assert.That(first, Is.Not.SameAs(second));
        Assert.That(first.Description.Root, Has.Count.EqualTo(1));
        Assert.That(second.Description.Root, Has.Count.EqualTo(2));
    }

    [Test]
    public void FieldMethods_ReturnTheSameBuilder_SoTheyCanBeChained()
    {
        var builder = ConfigBuilder.Create("anna", "demo");

        Assert.That(builder.Text("a", f => { }), Is.SameAs(builder));
        Assert.That(builder.Integer("b", f => { }), Is.SameAs(builder));
        Assert.That(builder.Decimal("c", f => { }), Is.SameAs(builder));
        Assert.That(builder.Bool("d", f => { }), Is.SameAs(builder));
        Assert.That(builder.Choice("e", f => { }), Is.SameAs(builder));
        Assert.That(builder.MultiChoice("f", f => { }), Is.SameAs(builder));
        Assert.That(builder.Time("g", f => { }), Is.SameAs(builder));
        Assert.That(builder.Date("h", f => { }), Is.SameAs(builder));
        Assert.That(builder.DateTime("i", f => { }), Is.SameAs(builder));
        Assert.That(builder.Duration("j", f => { }), Is.SameAs(builder));
        Assert.That(builder.Page("k", p => { }), Is.SameAs(builder));
        Assert.That(builder.Group("l", g => { }), Is.SameAs(builder));
        Assert.That(builder.Title("t"), Is.SameAs(builder));
        Assert.That(builder.Version("1.0.0"), Is.SameAs(builder));
        Assert.That(builder.RequireLibrary("1.0.0"), Is.SameAs(builder));
    }

    // The first example of the plan: simple fields without pages.
    [Test]
    public void Example_SimpleConfig_BuildsTheExpectedTree()
    {
        ConfigDescription description = ConfigBuilder
            .Create("anna", "subathon")
            .Version("1.2.0")
            .Text("greeting", f => f.Label("Greeting").Label("de", "Begrüßung").Default("Hello"))
            .Decimal("volume", f => f.Label("Volume").Min(0).Max(1).Step(0.1m).Default(0.5m))
            .Choice("mode", f => f.Label("Mode").Optional().Option("fast", "Fast").Option("slow", "Slow"))
            .Build()
            .Description;

        Assert.That(description.OwnerId, Is.EqualTo("anna.subathon"));
        Assert.That(description.Version.ToString(), Is.EqualTo("1.2.0"));
        AssertKeys(description.Root.Select(node => node.Key), "greeting", "volume", "mode");
        var greeting = (TextFieldNode)description.FindByKey("greeting")!;
        Assert.That(greeting.Default, Is.EqualTo("Hello"));
        Assert.That(greeting.Label.Entries, Has.Count.EqualTo(2));
        var volume = (DecimalFieldNode)description.FindByKey("volume")!;
        Assert.That(volume.Step, Is.EqualTo(0.1m));
        var mode = (ChoiceFieldNode)description.FindByKey("mode")!;
        Assert.That(mode.Required, Is.False);
        AssertKeys(mode.Options.Select(option => option.Value), "fast", "slow");
    }

    // The second example of the plan: pages, a folder, a group with a switch.
    [Test]
    public void Example_ConfigWithPagesAndGroups_BuildsTheExpectedTree()
    {
        ConfigDescription description = ConfigBuilder
            .Create("anna", "streaming")
            .Title("Streaming")
            .Page("platforms", p =>
                p.Title("Platforms")
                    .Icon("Globe")
                    .Page("twitch", t =>
                        t.Title("Twitch")
                            .Group("emotes", g =>
                                g.Title("Emote Handlers")
                                    .Expanded()
                                    .Switch("emotes_enabled")
                                    .Bool("bttv", f => f.Label("BetterTTV"))
                                    .Bool("seventv", f => f.Label("SevenTV"))
                                    .Duration("cooldown", f => f.Label("Cooldown").AllowDays().Optional())
                            )
                    )
            )
            .Build()
            .Description;

        var platforms = (PageNode)description.Root[0];
        Assert.That(platforms.Icon, Is.EqualTo("Globe"));
        var twitch = (PageNode)platforms.Children[0];
        var emotes = (GroupNode)twitch.Children[0];
        Assert.That(emotes.Expanded, Is.True);
        Assert.That(emotes.Switch!.Key, Is.EqualTo("emotes_enabled"));
        AssertKeys(emotes.Children.Select(child => child.Key), "bttv", "seventv", "cooldown");
        AssertKeys(description.Fields().Select(field => field.Key), "emotes_enabled", "bttv", "seventv", "cooldown");
        Assert.That(((DurationFieldNode)description.FindByKey("cooldown")!).AllowDays, Is.True);
    }

    [Test]
    public void GroupBuilder_HasNoMethodsToAddPagesOrGroups_SoTheyCannotBeNested()
    {
        string[] names = typeof(GroupBuilder)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Select(method => method.Name)
            .ToArray();

        Assert.That(names, Does.Not.Contain("Page"));
        Assert.That(names, Does.Not.Contain("Group"));
        Assert.That(names, Does.Contain("Text"));
    }

    [Test]
    public void PageBuilderAndConfigBuilder_CanAddPagesAndGroups()
    {
        foreach (Type builder in new[] { typeof(PageBuilder), typeof(ConfigBuilder) })
        {
            Assert.That(builder.GetMethod("Page"), Is.Not.Null, builder.Name);
            Assert.That(builder.GetMethod("Group"), Is.Not.Null, builder.Name);
        }
    }
}
