using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Validation.Input.Rules;

[TestFixture]
public class NumberInputRulesTests
{
    [Test]
    public void Check_AcceptsValuesInTheRange()
    {
        Assert.That(NumberInputRules.Check("k", 5m, 0m, 10m, null), Is.Null);
    }

    [Test]
    public void Check_ReportsTheRangeBeforeTheStep()
    {
        InputError? error = NumberInputRules.Check("k", 11m, 0m, 10m, 3m);

        Assert.That(error!.Code, Is.EqualTo(InputErrorCode.OutOfRange));
    }

    [TestCase("0.5", true)]
    [TestCase("1.0", true)]
    [TestCase("0.75", false)]
    [TestCase("0.05", false)]
    public void Check_CountsTheStepFromTheMinimum(string value, bool valid)
    {
        InputError? error = NumberInputRules.Check(
            "k",
            decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture),
            0m,
            2m,
            0.5m
        );

        Assert.That(error is null, Is.EqualTo(valid));
    }

    [Test]
    public void Check_CountsTheStepFromTheMinimumNotFromZero()
    {
        Assert.That(NumberInputRules.Check("k", 7m, 1m, 100m, 3m), Is.Null);
        Assert.That(NumberInputRules.Check("k", 6m, 1m, 100m, 3m)!.Code, Is.EqualTo(InputErrorCode.NotOnStep));
    }

    [Test]
    public void Check_CountsTheStepFromZeroWithoutAMinimum()
    {
        Assert.That(NumberInputRules.Check("k", 9m, null, null, 3m), Is.Null);
        Assert.That(NumberInputRules.Check("k", 10m, null, null, 3m)!.Code, Is.EqualTo(InputErrorCode.NotOnStep));
    }

    [Test]
    public void Check_ComputesTheStepExactlyWithDecimals()
    {
        Assert.That(NumberInputRules.Check("k", 0.3m, 0m, 1m, 0.1m), Is.Null);
        Assert.That(NumberInputRules.Check("k", 0.35m, 0m, 1m, 0.05m), Is.Null);
    }

    [Test]
    public void Check_NamesTheStepAndTheStartInTheError()
    {
        InputError? error = NumberInputRules.Check("k", 6m, 1m, 100m, 3m);

        Assert.That(error!.Args, Is.EqualTo(new object[] { 3m, 1m }));
        Assert.That(error.FieldKey, Is.EqualTo("k"));
    }

    [Test]
    public void Check_IgnoresAStepOfZeroOrLess()
    {
        Assert.That(NumberInputRules.Check("k", 5m, null, null, 0m), Is.Null);
        Assert.That(NumberInputRules.Check("k", 5m, null, null, -1m), Is.Null);
    }
}
