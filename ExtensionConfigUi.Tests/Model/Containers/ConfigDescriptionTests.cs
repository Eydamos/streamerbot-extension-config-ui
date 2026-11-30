using System;
using System.Collections.Generic;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;

namespace ExtensionConfigUi.Tests.Model.Containers;

[TestFixture]
public class ConfigDescriptionTests
{
    [Test]
    public void Constructor_StoresAllValues()
    {
        LocalizedText title = Localized("Subathon");
        SemanticVersion version = Version("1.2.0");
        SemanticVersion required = Version("1.0.0");
        TextFieldNode field = TextField("a");

        var description = new ConfigDescription("anna", "subathon", title, version, required, new Node[] { field });

        Assert.That(description.Author, Is.EqualTo("anna"));
        Assert.That(description.Name, Is.EqualTo("subathon"));
        Assert.That(description.Title, Is.SameAs(title));
        Assert.That(description.Version, Is.SameAs(version));
        Assert.That(description.RequiredLibrary, Is.SameAs(required));
        Assert.That(description.Root, Is.EqualTo(new Node[] { field }));
    }

    [Test]
    public void Constructor_WithoutTitleAndRequiredLibrary_HasNullForBoth()
    {
        ConfigDescription description = Description(TextField("a"));

        Assert.That(description.Title, Is.Null);
        Assert.That(description.RequiredLibrary, Is.Null);
    }

    [Test]
    public void Constructor_RejectsNullAuthorNameVersionAndRoot()
    {
        SemanticVersion version = Version("1.0.0");
        Node[] root = { TextField("a") };

        Assert.Throws<ArgumentNullException>(() => new ConfigDescription(null!, "n", null, version, null, root));
        Assert.Throws<ArgumentNullException>(() => new ConfigDescription("a", null!, null, version, null, root));
        Assert.Throws<ArgumentNullException>(() => new ConfigDescription("a", "n", null, null!, null, root));
        Assert.Throws<ArgumentNullException>(() => new ConfigDescription("a", "n", null, version, null, null!));
    }

    [Test]
    public void Root_IsCopied_AndTheListCannotBeChanged()
    {
        var root = new List<Node> { TextField("a") };
        var description = new ConfigDescription("anna", "demo", null, Version("1.0.0"), null, root);

        root.Add(TextField("b"));

        Assert.That(description.Root, Has.Count.EqualTo(1));
        Assert.Throws<NotSupportedException>(() => ((IList<Node>)description.Root).Add(TextField("c")));
    }

    [Test]
    public void OwnerId_JoinsAuthorAndName()
    {
        var description = new ConfigDescription("anna", "subathon", null, Version("1.0.0"), null, Array.Empty<Node>());

        Assert.That(description.OwnerId, Is.EqualTo("anna.subathon"));
    }

    [Test]
    public void Fields_ListsAllFieldsInDefinitionOrder_WithTheSwitchBeforeItsGroupFields()
    {
        TextFieldNode first = TextField("first");
        BoolFieldNode groupSwitch = Bool("emotes_enabled");
        TextFieldNode inGroup1 = TextField("in_group_1");
        TextFieldNode inGroup2 = TextField("in_group_2");
        TextFieldNode last = TextField("last");

        ConfigDescription description = Description(first, Group("emotes", groupSwitch, inGroup1, inGroup2), last);

        Assert.That(description.Fields(), Is.EqualTo(new FieldNode[] { first, groupSwitch, inGroup1, inGroup2, last }));
    }

    [Test]
    public void Fields_FindsFieldsInsideNestedPages()
    {
        TextFieldNode deep = TextField("deep");
        TextFieldNode other = TextField("other");

        ConfigDescription description = Description(Page("folder", Page("leaf", deep), Page("leaf2", other)));

        Assert.That(description.Fields(), Is.EqualTo(new FieldNode[] { deep, other }));
    }

    [Test]
    public void Fields_OfAGroupWithoutSwitch_ListsOnlyItsFields()
    {
        TextFieldNode inGroup = TextField("in_group");

        ConfigDescription description = Description(Group("g", null, inGroup));

        Assert.That(description.Fields(), Is.EqualTo(new FieldNode[] { inGroup }));
    }

    [Test]
    public void AllNodes_ListsPagesGroupsSwitchesAndFieldsDepthFirst()
    {
        TextFieldNode field = TextField("field");
        BoolFieldNode groupSwitch = Bool("switch");
        TextFieldNode inGroup = TextField("in_group");
        GroupNode group = Group("group", groupSwitch, inGroup);
        PageNode leaf = Page("leaf", field, group);
        PageNode folder = Page("folder", leaf);

        ConfigDescription description = Description(folder);

        Assert.That(
            description.AllNodes(),
            Is.EqualTo(new Node[] { folder, leaf, field, group, groupSwitch, inGroup })
        );
    }

    [Test]
    public void FindByKey_FindsPagesGroupsSwitchesAndFields()
    {
        TextFieldNode field = TextField("field");
        BoolFieldNode groupSwitch = Bool("switch");
        GroupNode group = Group("group", groupSwitch, TextField("in_group"));
        PageNode page = Page("page", field, group);

        ConfigDescription description = Description(page);

        Assert.That(description.FindByKey("page"), Is.SameAs(page));
        Assert.That(description.FindByKey("field"), Is.SameAs(field));
        Assert.That(description.FindByKey("group"), Is.SameAs(group));
        Assert.That(description.FindByKey("switch"), Is.SameAs(groupSwitch));
    }

    [Test]
    public void FindByKey_ForAMissingKey_ReturnsNull()
    {
        Assert.That(Description(TextField("a")).FindByKey("missing"), Is.Null);
    }

    [Test]
    public void FindByKey_IsCaseSensitive()
    {
        Assert.That(Description(TextField("a")).FindByKey("A"), Is.Null);
    }

    [Test]
    public void FindByKey_WithADuplicateKey_ReturnsTheFirstNode_AndDoesNotThrow()
    {
        TextFieldNode first = TextField("same");
        TextFieldNode second = TextField("same");

        ConfigDescription description = Description(first, second);

        Assert.That(description.FindByKey("same"), Is.SameAs(first));
        Assert.That(description.Fields(), Has.Count.EqualTo(2));
    }

    [Test]
    public void FindByKey_WithNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Description(TextField("a")).FindByKey(null!));
    }

    [Test]
    public void FieldsAndAllNodes_OfAnEmptyDescription_AreEmpty()
    {
        ConfigDescription description = Description();

        Assert.That(description.Fields(), Is.Empty);
        Assert.That(description.AllNodes(), Is.Empty);
    }

    [Test]
    public void FieldsAndAllNodes_CannotBeChangedThroughACast()
    {
        ConfigDescription description = Description(TextField("a"));

        Assert.Throws<NotSupportedException>(() => ((IList<FieldNode>)description.Fields()).Clear());
        Assert.Throws<NotSupportedException>(() => ((IList<Node>)description.AllNodes()).Clear());
    }
}
