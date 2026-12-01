using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;

namespace ExtensionConfigUi.Tests.Validation;

[TestFixture]
public class FieldActivityTests
{
    private static readonly TextFieldNode _inGroup = TextField("inGroup");
    private static readonly TextFieldNode _loose = TextField("loose");
    private static readonly BoolFieldNode _switch = Bool("on");

    private static ConfigDescription Described() =>
        Description(Group("g", _switch, _inGroup), Group("noSwitch", null, TextField("other")), _loose);

    private static ConfigValues Values(ConfigDescription description, bool switchIsOn) =>
        new(description, new List<KeyValuePair<string, object?>> { new("on", switchIsOn) });

    [Test]
    public void SwitchKeyOf_IsTheSwitchOfTheGroupOfTheField()
    {
        var activity = new FieldActivity(Described());

        Assert.That(activity.SwitchKeyOf(_inGroup), Is.EqualTo("on"));
    }

    [Test]
    public void SwitchKeyOf_IsNullForFieldsWithoutASwitchAndForTheSwitchItself()
    {
        ConfigDescription description = Described();
        var activity = new FieldActivity(description);

        Assert.That(activity.SwitchKeyOf(_loose), Is.Null);
        Assert.That(activity.SwitchKeyOf(_switch), Is.Null);
        Assert.That(activity.SwitchKeyOf(description.Fields().Single(field => field.Key == "other")), Is.Null);
    }

    [Test]
    public void IsActive_FollowsTheSwitch()
    {
        ConfigDescription description = Described();
        var activity = new FieldActivity(description);

        Assert.That(activity.IsActive(_inGroup, Values(description, true)), Is.True);
        Assert.That(activity.IsActive(_inGroup, Values(description, false)), Is.False);
    }

    [Test]
    public void IsActive_IsAlwaysTrueForTheSwitchAndForLooseFields()
    {
        ConfigDescription description = Described();
        var activity = new FieldActivity(description);
        ConfigValues off = Values(description, false);

        Assert.That(activity.IsActive(_switch, off), Is.True);
        Assert.That(activity.IsActive(_loose, off), Is.True);
    }

    [Test]
    public void Members_RejectNull()
    {
        ConfigDescription description = Described();
        var activity = new FieldActivity(description);

        Assert.Throws<ArgumentNullException>(() => _ = new FieldActivity(null!));
        Assert.Throws<ArgumentNullException>(() => activity.SwitchKeyOf(null!));
        Assert.Throws<ArgumentNullException>(() => activity.IsActive(_inGroup, null!));
    }
}
