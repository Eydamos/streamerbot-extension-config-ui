using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Snapshot;
using ExtensionConfigUi.Tests.Json;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Snapshot;

[TestFixture]
public class SnapshotValuesTests
{
    private static readonly string[] _ac = { "a", "c" };

    private static ConfigDescription Description => ValuesTestData.Description;

    private static SnapshotValues Values(params (string Key, object? Value)[] changes)
    {
        var values = new Dictionary<string, object?>();
        foreach ((string key, object? value) in changes)
        {
            values[key] = value;
        }

        return new SnapshotValues(Description, new ConfigValues(Description, values));
    }

    [Test]
    public void Constructor_WithoutDescriptionOrValues_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new SnapshotValues(null!, ConfigValues.Defaults(Description)));
        Assert.Throws<ArgumentNullException>(() => _ = new SnapshotValues(Description, null!));
    }

    [Test]
    public void TryRead_FieldWithAValue_ReturnsTheConvertedValue()
    {
        SnapshotValues values = Values(("count", 8L));

        Assert.That(values.TryRead("count", out int count), Is.True);
        Assert.That(count, Is.EqualTo(8));
    }

    [Test]
    public void TryRead_FieldWithADefault_ReturnsTheDefault()
    {
        Assert.That(Values().TryRead("greeting", out string greeting), Is.True);
        Assert.That(greeting, Is.EqualTo("Hello"));
    }

    [Test]
    public void TryRead_EmptyField_ReturnsFalseAndTheDefaultOfTheType()
    {
        Assert.That(Values().TryRead("note", out string note), Is.False);
        Assert.That(note, Is.Null);
        Assert.That(Values().TryRead("precise", out decimal precise), Is.False);
        Assert.That(precise, Is.EqualTo(0m));
    }

    [Test]
    public void TryRead_WithoutKey_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Values().TryRead<string>(null!, out _));
    }

    [TestCase("nothing")]
    [TestCase("g")]
    public void TryRead_KeyThatIsNoField_ThrowsAndPointsToTheSetupAction(string key)
    {
        ConfigKeyException exception = Assert.Throws<ConfigKeyException>(() => Values().TryRead(key, out string _))!;

        Assert.That(exception.Message, Does.Contain("'demo'").And.Contain("'" + key + "'").And.Contain("setup action"));
    }

    [Test]
    public void TryRead_WrongTypeOnAnEmptyField_StillThrows()
    {
        Assert.Throws<ConfigTypeException>(() => Values().TryRead("note", out int _));
    }

    [Test]
    public void TryRead_MultipleChoiceWithoutSelection_IsAnEmptyArrayAndNotEmpty()
    {
        Assert.That(Values().TryRead("extras", out string[] extras), Is.True);
        Assert.That(extras, Is.Empty);
    }

    [Test]
    public void TryRead_MultipleChoiceWithSelection_ReturnsTheSelection()
    {
        SnapshotValues values = Values(("tags", _ac));

        Assert.That(values.TryRead("tags", out string[] tags), Is.True);
        Assert.That(tags, Is.EqualTo(_ac));
    }

    [Test]
    public void TryRead_FieldInAnActiveGroup_ReturnsItsValue()
    {
        SnapshotValues values = Values(("g_on", true), ("g_text", "Hi"));

        Assert.That(values.TryRead("g_text", out string text), Is.True);
        Assert.That(text, Is.EqualTo("Hi"));
    }

    [Test]
    public void TryRead_FieldInAnInactiveGroup_IsEmptyAndTheValueStaysStored()
    {
        SnapshotValues values = Values(("g_on", false), ("g_text", "Hi"));

        Assert.That(values.TryRead("g_text", out string text), Is.False);
        Assert.That(text, Is.Null);
    }

    [Test]
    public void TryRead_TheSwitchOfAnInactiveGroup_StaysReadable()
    {
        SnapshotValues values = Values(("g_on", false));

        Assert.That(values.TryRead("g_on", out bool on), Is.True);
        Assert.That(on, Is.False);
    }

    [Test]
    public void TryRead_WrongTypeInAnInactiveGroup_StillThrows()
    {
        SnapshotValues values = Values(("g_on", false), ("g_text", "Hi"));

        Assert.Throws<ConfigTypeException>(() => values.TryRead("g_text", out int _));
    }

    [Test]
    public void TryRead_MultipleChoiceInAnInactiveGroup_IsEmptyNotAnEmptyArray()
    {
        ConfigDescription description = ConfigBuilderFor(g =>
            g.Title("Group")
                .Switch("g_on", false)
                .MultiChoice("g_tags", f => f.Label("Tags").Optional().Option("a", "A"))
        );
        var values = new SnapshotValues(description, ConfigValues.Defaults(description));

        Assert.That(values.TryRead("g_tags", out string[] tags), Is.False);
        Assert.That(tags, Is.Null);
    }

    private static ConfigDescription ConfigBuilderFor(
        Action<ExtensionConfigUi.Api.Builders.Containers.GroupBuilder> group
    ) => ConfigBuilder.Create("anna", "demo").Group("g", group).Build().Description;
}
