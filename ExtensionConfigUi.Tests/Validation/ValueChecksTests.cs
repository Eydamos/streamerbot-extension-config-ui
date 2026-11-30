using System.Globalization;
using ExtensionConfigUi.Validation;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Validation;

[TestFixture]
public class ValueChecksTests
{
    [TestCase(5, 0, 10, true)]
    [TestCase(0, 0, 10, true, Description = "on the minimum")]
    [TestCase(10, 0, 10, true, Description = "on the maximum")]
    [TestCase(-1, 0, 10, false)]
    [TestCase(11, 0, 10, false)]
    public void IsInRange_WithBothLimits_ChecksBoth(int value, int min, int max, bool expected)
    {
        Assert.That(ValueChecks.IsInRange<int>(value, min, max), Is.EqualTo(expected));
    }

    [Test]
    public void IsInRange_WithoutLimits_IsAlwaysTrue()
    {
        Assert.That(ValueChecks.IsInRange<int>(int.MinValue, null, null), Is.True);
        Assert.That(ValueChecks.IsInRange<int>(int.MaxValue, null, null), Is.True);
    }

    [Test]
    public void IsInRange_WithOneLimit_ChecksOnlyThatLimit()
    {
        Assert.That(ValueChecks.IsInRange<int>(5, 6, null), Is.False);
        Assert.That(ValueChecks.IsInRange<int>(5, null, 4), Is.False);
        Assert.That(ValueChecks.IsInRange<int>(5, null, 5), Is.True);
    }

    [TestCase("0.3", "0", "0.1", true, Description = "0.3 is three steps, exact with decimal")]
    [TestCase("0.35", "0", "0.1", false)]
    [TestCase("7", "1", "2", true, Description = "grid starts at the minimum")]
    [TestCase("6", "1", "2", false)]
    [TestCase("0", "0", "5", true)]
    public void IsOnStepGrid_WithMinimum_UsesTheMinimumAsOrigin(string value, string min, string step, bool expected)
    {
        decimal Parse(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);

        Assert.That(ValueChecks.IsOnStepGrid(Parse(value), Parse(min), Parse(step)), Is.EqualTo(expected));
    }

    [Test]
    public void IsOnStepGrid_WithoutMinimum_UsesZero()
    {
        Assert.That(ValueChecks.IsOnStepGrid(4m, null, 2m), Is.True);
        Assert.That(ValueChecks.IsOnStepGrid(3m, null, 2m), Is.False);
    }

    [TestCase(0L, true)]
    [TestCase(18L * 36_000_000_000L / 10L + 30L * 600_000_000L, true, Description = "18:30 as ticks")]
    [TestCase(600_000_000L + 10_000_000L, false, Description = "one minute and one second")]
    public void IsWholeMinute_OnlyAcceptsFullMinutes(long ticks, bool expected)
    {
        Assert.That(ValueChecks.IsWholeMinute(ticks), Is.EqualTo(expected));
    }
}
