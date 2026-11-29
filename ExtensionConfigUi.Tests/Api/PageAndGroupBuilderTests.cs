using System;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Api.ConfigBuilderTestHelper;

namespace ExtensionConfigUi.Tests.Api;

[TestFixture]
public class PageAndGroupBuilderTests
{
    private static ConfigDescription Describe(Action<ConfigBuilder> configure)
    {
        var builder = ConfigBuilder.Create("anna", "demo");
        configure(builder);
        return builder.Build().Description;
    }

    [Test]
    public void Page_StoresTitleSubtitleIconAndChildren()
    {
        ConfigDescription description = Describe(config =>
            config.Page("platforms", page =>
                page.Title("Platforms")
                    .Title("de", "Plattformen")
                    .Subtitle("Where you stream")
                    .Subtitle("de", "Wo du streamst")
                    .Icon("Globe")
                    .Text("note", field => { })
            )
        );

        var page = (PageNode)description.Root[0];
        Assert.That(page.Key, Is.EqualTo("platforms"));
        Assert.That(page.Title.Entries, Has.Count.EqualTo(2));
        Assert.That(page.Subtitle!.Entries, Has.Count.EqualTo(2));
        Assert.That(page.Icon, Is.EqualTo("Globe"));
        AssertKeys(page.Children.Select(child => child.Key), "note");
    }

    [Test]
    public void Page_WithoutSubtitleOrIcon_HasNone()
    {
        ConfigDescription description = Describe(config => config.Page("p", page => page.Title("P")));

        var page = (PageNode)description.Root[0];
        Assert.That(page.Subtitle, Is.Null);
        Assert.That(page.Icon, Is.Null);
    }

    [Test]
    public void Page_CanHoldPagesGroupsAndFieldsInOrder()
    {
        ConfigDescription description = Describe(config =>
            config.Page("p", page =>
                page.Text("a", f => { }).Group("g", group => group.Title("G")).Page("q", inner => inner.Title("Q"))
            )
        );

        var page = (PageNode)description.Root[0];
        AssertKeys(page.Children.Select(child => child.Key), "a", "g", "q");
        Assert.That(page.Children[1], Is.InstanceOf<GroupNode>());
        Assert.That(page.Children[2], Is.InstanceOf<PageNode>());
    }

    [Test]
    public void Page_IconSetTwice_ReportsSetTwiceForThePage()
    {
        ConfigBuilder builder = ConfigBuilder.Create("anna", "demo").Page("p", page => page.Icon("A").Icon("B"));

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => builder.Build());

        AssertSingleProblem(exception!, ProblemCode.SetTwice, "p");
        Assert.That(exception!.Problems[0].Message, Does.Contain("'Icon'"));
    }

    [Test]
    public void Page_RejectsNullArguments()
    {
        ConfigBuilder
            .Create("anna", "demo")
            .Page("p", page =>
            {
                Assert.Throws<ArgumentNullException>(() => page.Title(null!));
                Assert.Throws<ArgumentNullException>(() => page.Title(null!, "x"));
                Assert.Throws<ArgumentNullException>(() => page.Title("de", null!));
                Assert.Throws<ArgumentNullException>(() => page.Subtitle(null!));
                Assert.Throws<ArgumentNullException>(() => page.Subtitle(null!, "x"));
                Assert.Throws<ArgumentNullException>(() => page.Subtitle("de", null!));
                Assert.Throws<ArgumentNullException>(() => page.Icon(null!));
            });
    }

    [Test]
    public void Group_StoresTitleHelpExpandedAndFields()
    {
        ConfigDescription description = Describe(config =>
            config.Group("emotes", group =>
                group
                    .Title("Emotes")
                    .Title("de", "Emotes")
                    .Help("Which emotes to show.")
                    .Help("de", "Welche Emotes.")
                    .Expanded()
                    .Bool("bttv", f => { })
                    .Text("note", f => { })
            )
        );

        var group = (GroupNode)description.Root[0];
        Assert.That(group.Title.Entries, Has.Count.EqualTo(2));
        Assert.That(group.Help!.Entries, Has.Count.EqualTo(2));
        Assert.That(group.Expanded, Is.True);
        Assert.That(group.Switch, Is.Null);
        AssertKeys(group.Children.Select(child => child.Key), "bttv", "note");
    }

    [Test]
    public void Group_Default_IsCollapsedWithoutHelpOrSwitch()
    {
        ConfigDescription description = Describe(config => config.Group("g", group => group.Title("G")));

        var group = (GroupNode)description.Root[0];
        Assert.That(group.Expanded, Is.False);
        Assert.That(group.Help, Is.Null);
        Assert.That(group.Switch, Is.Null);
    }

    [Test]
    public void Group_Switch_IsARequiredBoolFieldThatIsOffByDefault()
    {
        ConfigDescription description = Describe(config =>
            config.Group("g", group => group.Title("Emotes").Switch("emotes_enabled"))
        );

        var group = (GroupNode)description.Root[0];
        Assert.That(group.Switch, Is.Not.Null);
        Assert.That(group.Switch!.Key, Is.EqualTo("emotes_enabled"));
        Assert.That(group.Switch.Required, Is.True);
        Assert.That(group.Switch.Default, Is.False);
        Assert.That(group.Switch.AsCheckbox, Is.False);
    }

    [Test]
    public void Group_Switch_CanBeOnByDefault()
    {
        ConfigDescription description = Describe(config =>
            config.Group("g", group => group.Title("G").Switch("on", defaultOn: true))
        );

        Assert.That(((GroupNode)description.Root[0]).Switch!.Default, Is.True);
    }

    [Test]
    public void Group_Switch_UsesACopyOfTheGroupTitleAsItsLabel()
    {
        ConfigDescription description = Describe(config =>
            config.Group("g", group => group.Title("Emotes").Title("de", "Emotes DE").Switch("on"))
        );

        LocalizedText label = ((GroupNode)description.Root[0]).Switch!.Label;
        Assert.That(label.Entries, Has.Count.EqualTo(2));
        Assert.That(label.TryGet("de", out string german), Is.True);
        Assert.That(german, Is.EqualTo("Emotes DE"));
    }

    [Test]
    public void Group_Switch_IsFoundByKey_AndListedAsAField()
    {
        ConfigDescription description = Describe(config =>
            config.Group("g", group => group.Title("G").Switch("on").Text("a", f => { }))
        );

        Assert.That(description.FindByKey("on"), Is.InstanceOf<BoolFieldNode>());
        AssertKeys(description.Fields().Select(field => field.Key), "on", "a");
    }

    [Test]
    public void Group_ExpandedOrSwitchSetTwice_ReportsSetTwiceForTheGroup()
    {
        ConfigBuilder expanded = ConfigBuilder.Create("anna", "demo").Group("g", group => group.Expanded().Expanded());
        ConfigBuilder switched = ConfigBuilder
            .Create("anna", "demo")
            .Group("g", group => group.Switch("a").Switch("b"));

        ConfigDefinitionException? first = Assert.Throws<ConfigDefinitionException>(() => expanded.Build());
        ConfigDefinitionException? second = Assert.Throws<ConfigDefinitionException>(() => switched.Build());

        AssertSingleProblem(first!, ProblemCode.SetTwice, "g");
        AssertSingleProblem(second!, ProblemCode.SetTwice, "g");
        Assert.That(first!.Problems[0].Message, Does.Contain("'Expanded'"));
        Assert.That(second!.Problems[0].Message, Does.Contain("'Switch'"));
    }

    [Test]
    public void Group_SwitchWithAnInvalidKey_ThrowsKeyInvalidWithTheKey()
    {
        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() =>
            ConfigBuilder.Create("anna", "demo").Group("g", group => group.Switch("Bad Key"))
        );

        AssertSingleProblem(exception!, ProblemCode.KeyInvalid, "Bad Key");
    }

    [Test]
    public void Group_RejectsNullArguments()
    {
        ConfigBuilder
            .Create("anna", "demo")
            .Group("g", group =>
            {
                Assert.Throws<ArgumentNullException>(() => group.Title(null!));
                Assert.Throws<ArgumentNullException>(() => group.Title(null!, "x"));
                Assert.Throws<ArgumentNullException>(() => group.Title("de", null!));
                Assert.Throws<ArgumentNullException>(() => group.Help(null!));
                Assert.Throws<ArgumentNullException>(() => group.Help(null!, "x"));
                Assert.Throws<ArgumentNullException>(() => group.Help("de", null!));
                Assert.Throws<ArgumentNullException>(() => group.Switch(null!));
            });
    }

    [Test]
    public void Group_FieldsInsideInheritTheirOwnSetTwiceProblems()
    {
        ConfigBuilder builder = ConfigBuilder
            .Create("anna", "demo")
            .Group("g", group => group.Text("t", field => field.Default("a").Default("b")));

        ConfigDefinitionException? exception = Assert.Throws<ConfigDefinitionException>(() => builder.Build());

        AssertSingleProblem(exception!, ProblemCode.SetTwice, "t");
    }
}
