using System;
using ExtensionConfigUi.Api.Builders.Fields;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Api.Builders.BuilderTestHelper;

namespace ExtensionConfigUi.Tests.Api.Builders.Fields;

[TestFixture]
public class TimeBuilderTests
{
    [Test]
    public void Time_StoresDefaultMinAndMax()
    {
        TimeFieldNode node = new TimeFieldBuilder()
            .Default(TimeSpan.FromHours(18))
            .Min(TimeSpan.FromHours(8))
            .Max(TimeSpan.FromHours(23))
            .Build("start", new BuildContext());

        Assert.That(node.Default, Is.EqualTo(TimeSpan.FromHours(18)));
        Assert.That(node.Min, Is.EqualTo(TimeSpan.FromHours(8)));
        Assert.That(node.Max, Is.EqualTo(TimeSpan.FromHours(23)));
        Assert.That(node.Required, Is.True);
    }

    [Test]
    public void Time_WithoutSettings_HasNoValues_AndMidnightIsNotMistakenForNoValue()
    {
        TimeFieldNode empty = new TimeFieldBuilder().Build("start", new BuildContext());
        TimeFieldNode midnight = new TimeFieldBuilder().Default(TimeSpan.Zero).Build("start", new BuildContext());

        Assert.That(empty.Default, Is.Null);
        Assert.That(empty.Min, Is.Null);
        Assert.That(empty.Max, Is.Null);
        Assert.That(midnight.Default, Is.EqualTo(TimeSpan.Zero));
    }

    [Test]
    public void Date_DropsTheTimeOfDay()
    {
        var moment = new DateTime(2026, 12, 24, 18, 30, 0);

        DateFieldNode node = new DateFieldBuilder()
            .Default(moment)
            .Min(moment.AddDays(-1))
            .Max(moment.AddDays(1))
            .Build("day", new BuildContext());

        Assert.That(node.Default, Is.EqualTo(new DateTime(2026, 12, 24)));
        Assert.That(node.Min, Is.EqualTo(new DateTime(2026, 12, 23)));
        Assert.That(node.Max, Is.EqualTo(new DateTime(2026, 12, 25)));
    }

    [Test]
    public void Date_WithoutSettings_HasNoValues()
    {
        DateFieldNode node = new DateFieldBuilder().Optional().Build("day", new BuildContext());

        Assert.That(node.Default, Is.Null);
        Assert.That(node.Min, Is.Null);
        Assert.That(node.Max, Is.Null);
        Assert.That(node.Required, Is.False);
    }

    [Test]
    public void DateTime_KeepsTheValuesAsGiven_AndIgnoresTheKind()
    {
        var utc = new DateTime(2026, 12, 24, 18, 30, 0, DateTimeKind.Utc);

        DateTimeFieldNode node = new DateTimeFieldBuilder().Default(utc).Build("at", new BuildContext());

        Assert.That(node.Default, Is.EqualTo(utc));
        Assert.That(node.Default!.Value.Hour, Is.EqualTo(18));
    }

    [Test]
    public void DateTime_StoresMinAndMax()
    {
        var moment = new DateTime(2026, 12, 24, 18, 30, 0);

        DateTimeFieldNode node = new DateTimeFieldBuilder()
            .Min(moment)
            .Max(moment.AddHours(2))
            .Build("at", new BuildContext());

        Assert.That(node.Min, Is.EqualTo(moment));
        Assert.That(node.Max, Is.EqualTo(moment.AddHours(2)));
        Assert.That(node.Default, Is.Null);
    }

    [Test]
    public void Duration_StoresDefaultMinMaxAndAllowDays()
    {
        DurationFieldNode node = new DurationFieldBuilder()
            .Default(TimeSpan.FromHours(1))
            .Min(TimeSpan.FromMinutes(1))
            .Max(TimeSpan.FromDays(7))
            .AllowDays()
            .Build("left", new BuildContext());

        Assert.That(node.Default, Is.EqualTo(TimeSpan.FromHours(1)));
        Assert.That(node.Min, Is.EqualTo(TimeSpan.FromMinutes(1)));
        Assert.That(node.Max, Is.EqualTo(TimeSpan.FromDays(7)));
        Assert.That(node.AllowDays, Is.True);
    }

    [Test]
    public void Duration_WithoutSettings_HasNoValuesAndNoDays()
    {
        DurationFieldNode node = new DurationFieldBuilder().Build("left", new BuildContext());

        Assert.That(node.Default, Is.Null);
        Assert.That(node.Min, Is.Null);
        Assert.That(node.Max, Is.Null);
        Assert.That(node.AllowDays, Is.False);
    }

    [TestCase("Default")]
    [TestCase("Min")]
    [TestCase("Max")]
    public void TimeLikeBuilders_SetTwice_ReportTheSetter(string setter)
    {
        var context = new BuildContext();
        var time = new TimeFieldBuilder();
        var date = new DateFieldBuilder();
        var dateTime = new DateTimeFieldBuilder();
        var duration = new DurationFieldBuilder();

        for (int times = 0; times < 2; times++)
        {
            switch (setter)
            {
                case "Default":
                    time.Default(TimeSpan.Zero);
                    date.Default(DateTime.Today);
                    dateTime.Default(DateTime.Today);
                    duration.Default(TimeSpan.Zero);
                    break;
                case "Min":
                    time.Min(TimeSpan.Zero);
                    date.Min(DateTime.Today);
                    dateTime.Min(DateTime.Today);
                    duration.Min(TimeSpan.Zero);
                    break;
                default:
                    time.Max(TimeSpan.Zero);
                    date.Max(DateTime.Today);
                    dateTime.Max(DateTime.Today);
                    duration.Max(TimeSpan.Zero);
                    break;
            }
        }

        time.Build("t", context);
        date.Build("d", context);
        dateTime.Build("dt", context);
        duration.Build("du", context);

        AssertSetTwice(context, "t", setter);
        AssertSetTwice(context, "d", setter);
        AssertSetTwice(context, "dt", setter);
        AssertSetTwice(context, "du", setter);
    }

    [Test]
    public void Duration_AllowDaysSetTwice_ReportsSetTwice()
    {
        var context = new BuildContext();

        new DurationFieldBuilder().AllowDays().AllowDays().Build("left", context);

        AssertSetTwice(context, "left", "AllowDays");
    }
}
