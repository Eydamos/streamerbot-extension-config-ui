using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.Input.InputTestData;

namespace ExtensionConfigUi.Tests.Validation.Input.Rules;

[TestFixture]
public class FormRulesTests
{
    private static ConfigValues Values(ConfigDescription description, params (string Key, object? Value)[] values) =>
        new(description, values.Select(pair => new KeyValuePair<string, object?>(pair.Key, pair.Value)));

    private static List<string> Keys(IReadOnlyList<InputError> errors) =>
        errors.Select(error => error.FieldKey!).ToList();

    [Test]
    public void CheckAll_ReturnsNoErrorsForValidValues()
    {
        ConfigDescription description = Description(Integer(true, 0, 10), TextOf(true));

        Assert.That(FormRules.CheckAll(description, Values(description, ("integer", 5L), ("text", "x"))), Is.Empty);
    }

    [Test]
    public void CheckAll_ReturnsTheErrorsInTheOrderOfTheDefinition()
    {
        ConfigDescription description = Description(TextOf(true), Integer(true, 0, 10), Decimal(true, 0, 1));

        IReadOnlyList<InputError> errors = FormRules.CheckAll(description, Values(description, ("integer", 11L)));

        Assert.That(Keys(errors), Is.EqualTo(Strs("text", "integer", "decimal")));
    }

    [Test]
    public void CheckAll_ChecksFieldsOnPagesAndInGroups()
    {
        ConfigDescription description = Description(
            Page("p", Group("g", null, TextOf(true))),
            Group("h", null, Integer(true, 1, 2))
        );

        IReadOnlyList<InputError> errors = FormRules.CheckAll(description, Values(description, ("integer", 9L)));

        Assert.That(Keys(errors), Is.EqualTo(Strs("text", "integer")));
    }

    [Test]
    public void CheckAll_SkipsFieldsOfAGroupThatIsSwitchedOff()
    {
        ConfigDescription description = Description(Group("g", Bool("on"), TextOf(true), Integer(true, 0, 10)));

        IReadOnlyList<InputError> off = FormRules.CheckAll(
            description,
            Values(description, ("on", false), ("integer", 99L))
        );
        IReadOnlyList<InputError> on = FormRules.CheckAll(
            description,
            Values(description, ("on", true), ("integer", 99L))
        );

        Assert.That(off, Is.Empty);
        Assert.That(Keys(on), Is.EqualTo(Strs("text", "integer")));
    }

    [Test]
    public void CheckAll_RejectsNull()
    {
        ConfigDescription description = Description(TextOf(true));

        Assert.Throws<System.ArgumentNullException>(() => FormRules.CheckAll(null!, Values(description)));
        Assert.Throws<System.ArgumentNullException>(() => FormRules.CheckAll(description, null!));
    }
}
