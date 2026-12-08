using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Structure;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

// The folder is named like the production folder ViewModels/Structure. "Structure" is a keyword of Visual Basic, which only
// matters for public types: this test project is not a library that other languages use.
#pragma warning disable CA1716
namespace ExtensionConfigUi.Tests.ViewModels.Structure;

#pragma warning restore CA1716

[TestFixture]
public class StructureViewModelTests
{
    private static TextFieldViewModel Text(string key, string? value = "x", bool required = true)
    {
        var node = new TextFieldNode(key, Localized(key), null, required, null, null);
        var field = new TextFieldViewModel(node, English);
        field.Load(value);
        return field;
    }

    private static BoolFieldViewModel Switch(bool isOn)
    {
        var field = new BoolFieldViewModel(Bool("on"), English);
        field.Load(isOn);
        return field;
    }

    private static GroupViewModel Group(BoolFieldViewModel? groupSwitch, params FieldViewModel[] fields) =>
        new(ModelTestData_Group(groupSwitch is not null), English, groupSwitch, fields);

    private static GroupNode ModelTestData_Group(bool withSwitch) =>
        ExtensionConfigUi.Tests.Model.ModelTestData.Group("g", withSwitch ? Bool("on") : null, TextField("x"));

    [Test]
    public void Group_TakesTitleHelpAndExpandedFromTheModel()
    {
        var node = new GroupNode(
            "g",
            Texts("en", "Group"),
            Texts("en", "Help"),
            true,
            null,
            new List<FieldNode> { TextField("x") }
        );

        var group = new GroupViewModel(node, English, null, new List<FieldViewModel>());

        Assert.That(group.Title, Is.EqualTo("Group"));
        Assert.That(group.Help, Is.EqualTo("Help"));
        Assert.That(group.IsExpanded, Is.True);
        Assert.That(Group(null, Text("a")).IsExpanded, Is.False);
    }

    [Test]
    public void Group_WithASwitchTurnsItsFieldsOnAndOff()
    {
        BoolFieldViewModel groupSwitch = Switch(true);
        TextFieldViewModel field = Text("a");
        GroupViewModel group = Group(groupSwitch, field);

        Assert.That(field.IsActive, Is.True);
        groupSwitch.Value = false;
        Assert.That(field.IsActive, Is.False);
        groupSwitch.Value = true;

        Assert.That(field.IsActive, Is.True);
        Assert.That(group.Switch, Is.SameAs(groupSwitch));
        Assert.That(group.Fields, Has.Count.EqualTo(1));
    }

    [Test]
    public void Group_WithoutASwitchKeepsItsFieldsActive()
    {
        TextFieldViewModel field = Text("a");
        GroupViewModel group = Group(null, field);

        Assert.That(field.IsActive, Is.True);
        Assert.That(group.Switch, Is.Null);
    }

    [Test]
    public void Group_ShowsTheMarksOfItsFields()
    {
        TextFieldViewModel field = Text("a", null);
        field.SetBaseline(new StoredBaseline("old", false, true));
        GroupViewModel group = Group(null, field, Text("b"));

        Assert.That(group.HasNew, Is.True);
        Assert.That(group.HasChanged, Is.True);
        Assert.That(group.HasError, Is.False);
        field.Touch();
        Assert.That(group.HasError, Is.True);
        field.Value = "fixed";
        Assert.That(group.HasError, Is.False);
    }

    [Test]
    public void Group_ShowsTheMarksOfItsSwitchToo()
    {
        BoolFieldViewModel groupSwitch = Switch(false);
        groupSwitch.SetBaseline(new StoredBaseline(true, false, false));
        GroupViewModel group = Group(groupSwitch, Text("a"));

        Assert.That(group.HasChanged, Is.True);
    }

    [Test]
    public void Group_AFieldThatIsOffShowsNoError()
    {
        BoolFieldViewModel groupSwitch = Switch(false);
        TextFieldViewModel field = Text("a", null);
        field.Touch();
        GroupViewModel group = Group(groupSwitch, field);

        Assert.That(field.IsActive, Is.False);
        Assert.That(group.HasError, Is.False);
    }

    [Test]
    public void IsExpanded_ReportsItsChange()
    {
        GroupViewModel group = Group(null, Text("a"));
        List<string> changes = RecordChanges(group);

        group.IsExpanded = true;

        Assert.That(changes, Is.EqualTo(new List<string> { "IsExpanded" }));
    }

    [Test]
    public void Page_ShowsTheMarksOfEverythingInsideIt()
    {
        TextFieldViewModel field = Text("a", null);
        GroupViewModel group = Group(null, Text("b"));
        var page = new PageViewModel(Page("p"), English, new List<NodeViewModel> { field, group }, new PageSelection());

        Assert.That(page.HasError, Is.False);
        field.Touch();

        Assert.That(page.HasError, Is.True);
    }

    [Test]
    public void Page_IsAFolderIfItHoldsPages()
    {
        var leaf = new PageViewModel(Page("leaf"), English, new List<NodeViewModel> { Text("a") }, new PageSelection());
        var folder = new PageViewModel(Page("folder"), English, new List<NodeViewModel> { leaf }, new PageSelection());

        Assert.That(folder.IsFolder, Is.True);
        Assert.That(leaf.IsFolder, Is.False);
        Assert.That(folder.HasError, Is.False);
    }

    [Test]
    public void Page_TakesTitleSubtitleAndIconFromTheModel()
    {
        var node = new PageNode("p", Texts("en", "Twitch"), Texts("en", "Chat"), "Settings", new List<Node>());

        var page = new PageViewModel(node, English, new List<NodeViewModel>(), new PageSelection());

        Assert.That(page.Title, Is.EqualTo("Twitch"));
        Assert.That(page.Subtitle, Is.EqualTo("Chat"));
        Assert.That(page.IconName, Is.EqualTo("Settings"));
        Assert.That(page.Key, Is.EqualTo("p"));
    }

    [Test]
    public void Marks_ChangeWhenOneOfTheFieldsChangesItsState()
    {
        TextFieldViewModel field = Text("a", "hello");
        field.SetBaseline(new StoredBaseline("hello", false, false));
        GroupViewModel group = Group(null, field);
        Assert.That(group.HasChanged, Is.False);

        field.Value = "other";

        Assert.That(group.HasChanged, Is.True);
        Assert.That(group.Fields.Select(item => item.Key), Is.EqualTo(new List<string> { "a" }));
    }

    [Test]
    public void EveryNode_CarriesTheTextsOfItsMarks_InTheLanguageOfTheUser()
    {
        var field = new TextFieldViewModel(TextField("a"), German);
        var group = new GroupViewModel(ModelTestData_Group(false), German, null, new List<FieldViewModel> { field });
        var page = new PageViewModel(Page("p"), German, new List<NodeViewModel> { group }, new PageSelection());

        var expected = new MarkTexts(German);
        foreach (NodeViewModel node in new NodeViewModel[] { field, group, page })
        {
            Assert.That(
                new[] { node.Marks.New, node.Marks.Error, node.Marks.Changed },
                Is.EqualTo(new[] { expected.New, expected.Error, expected.Changed }),
                node.Key
            );
        }
    }

    [Test]
    public void MarkTexts_AreInTheLanguageOfTheUser()
    {
        var english = new MarkTexts(English);
        var german = new MarkTexts(German);

        Assert.That(english.New, Is.EqualTo("New"));
        Assert.That(english.Error, Is.EqualTo("Contains errors"));
        Assert.That(english.Changed, Is.EqualTo("Changed"));
        Assert.That(german.New, Is.EqualTo("Neu"));
        Assert.That(german.Error, Is.EqualTo("Enthält Fehler"));
        Assert.That(german.Changed, Is.EqualTo("Geändert"));
    }
}
