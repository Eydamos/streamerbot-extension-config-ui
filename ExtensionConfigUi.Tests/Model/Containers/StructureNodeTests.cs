using System;
using System.Collections.Generic;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;

namespace ExtensionConfigUi.Tests.Model.Containers;

[TestFixture]
public class StructureNodeTests
{
    [Test]
    public void PageNode_StoresTitleSubtitleIconAndChildren()
    {
        LocalizedText title = Localized("Platforms");
        LocalizedText subtitle = Localized("Where you stream.");
        TextFieldNode child = TextField("a");

        var page = new PageNode("platforms", title, subtitle, "Globe", new Node[] { child });

        Assert.That(page.Key, Is.EqualTo("platforms"));
        Assert.That(page.Title, Is.SameAs(title));
        Assert.That(page.Subtitle, Is.SameAs(subtitle));
        Assert.That(page.Icon, Is.EqualTo("Globe"));
        Assert.That(page.Children, Is.EqualTo(new Node[] { child }));
    }

    [Test]
    public void PageNode_WithoutOptionalValues_HasNullSubtitleAndIcon()
    {
        PageNode page = Page("p", TextField("a"));

        Assert.That(page.Subtitle, Is.Null);
        Assert.That(page.Icon, Is.Null);
    }

    [Test]
    public void PageNode_CopiesTheChildren_AndTheListCannotBeChanged()
    {
        var children = new List<Node> { TextField("a") };
        var page = new PageNode("p", Localized("P"), null, null, children);

        children.Add(TextField("b"));

        Assert.That(page.Children, Has.Count.EqualTo(1));
        Assert.Throws<NotSupportedException>(() => ((IList<Node>)page.Children).Add(TextField("c")));
    }

    [Test]
    public void PageNode_RejectsNullTitle()
    {
        Assert.Throws<ArgumentNullException>(() => new PageNode("p", null!, null, null, Array.Empty<Node>()));
    }

    [Test]
    public void GroupNode_StoresTitleHelpExpandedSwitchAndChildren()
    {
        LocalizedText title = Localized("Emotes");
        LocalizedText help = Localized("Which emotes to show.");
        BoolFieldNode groupSwitch = Bool("emotes_enabled");
        TextFieldNode child = TextField("a");

        var group = new GroupNode("emotes", title, help, true, groupSwitch, new FieldNode[] { child });

        Assert.That(group.Title, Is.SameAs(title));
        Assert.That(group.Help, Is.SameAs(help));
        Assert.That(group.Expanded, Is.True);
        Assert.That(group.Switch, Is.SameAs(groupSwitch));
        Assert.That(group.Children, Is.EqualTo(new FieldNode[] { child }));
    }

    [Test]
    public void GroupNode_WithoutSwitchOrHelp_HasNullSwitchAndHelp()
    {
        GroupNode group = Group("g", null, TextField("a"));

        Assert.That(group.Switch, Is.Null);
        Assert.That(group.Help, Is.Null);
        Assert.That(group.Expanded, Is.False);
    }

    [Test]
    public void GroupNode_CopiesTheChildren_AndTheListCannotBeChanged()
    {
        var children = new List<FieldNode> { TextField("a") };
        var group = new GroupNode("g", Localized("G"), null, false, null, children);

        children.Add(TextField("b"));

        Assert.That(group.Children, Has.Count.EqualTo(1));
        Assert.Throws<NotSupportedException>(() => ((IList<FieldNode>)group.Children).Add(TextField("c")));
    }

    [Test]
    public void GroupNode_RejectsNullTitle()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new GroupNode("g", null!, null, false, null, Array.Empty<FieldNode>())
        );
    }
}
