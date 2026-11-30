using System;
using System.Globalization;
using ExtensionConfigUi.Json.Codecs;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json.Codecs;

[TestFixture]
public class ValueFormatTests
{
    [TestCase("00:00:00", 0, 0, 0)]
    [TestCase("18:30:00", 18, 30, 0)]
    [TestCase("23:59:00", 23, 59, 0)]
    [TestCase("23:59:59", 23, 59, 59)]
    public void Time_RoundTrips(string text, int hours, int minutes, int seconds)
    {
        var expected = new TimeSpan(hours, minutes, seconds);

        Assert.That(ValueFormat.Time.TryParse(text, out TimeSpan parsed), Is.True);
        Assert.That(parsed, Is.EqualTo(expected));
        Assert.That(ValueFormat.Time.Format(expected), Is.EqualTo(text));
    }

    [TestCase("24:00:00")]
    [TestCase("1.00:00:00", Description = "with days")]
    [TestCase("-01:00:00")]
    [TestCase("18:30", Description = "no seconds")]
    [TestCase("18:30:00.5")]
    [TestCase("8:30:00", Description = "one digit hour")]
    [TestCase("6:30 PM")]
    [TestCase("")]
    [TestCase(null)]
    public void TryParseTime_BadText_Fails(string? text)
    {
        Assert.That(ValueFormat.Time.TryParse(text, out _), Is.False);
    }

    [Test]
    public void Date_RoundTripsAndDropsNothing()
    {
        Assert.That(ValueFormat.Date.TryParse("2026-12-24", out DateTime parsed), Is.True);
        Assert.That(parsed, Is.EqualTo(new DateTime(2026, 12, 24)));
        Assert.That(ValueFormat.Date.Format(new DateTime(2026, 12, 24, 15, 0, 0)), Is.EqualTo("2026-12-24"));
    }

    [TestCase("2026-12-24T10:00:00")]
    [TestCase("24.12.2026")]
    [TestCase("2026-2-4")]
    [TestCase("2026-13-01")]
    [TestCase("2026-02-30")]
    [TestCase("")]
    [TestCase(null)]
    public void TryParseDate_BadText_Fails(string? text)
    {
        Assert.That(ValueFormat.Date.TryParse(text, out _), Is.False);
    }

    [Test]
    public void DateTime_RoundTripsAsLocalTimeWithoutZone()
    {
        Assert.That(ValueFormat.DateAndTime.TryParse("2026-12-24T18:30:00", out DateTime parsed), Is.True);
        Assert.That(parsed, Is.EqualTo(new DateTime(2026, 12, 24, 18, 30, 0)));
        Assert.That(parsed.Kind, Is.EqualTo(DateTimeKind.Unspecified));
        Assert.That(ValueFormat.DateAndTime.Format(parsed), Is.EqualTo("2026-12-24T18:30:00"));
    }

    [TestCase("2026-12-24")]
    [TestCase("2026-12-24 18:30:00", Description = "space instead of T")]
    [TestCase("2026-12-24T18:30:00Z", Description = "time zone")]
    [TestCase("2026-12-24T18:30:00.5")]
    [TestCase("2026-12-24T24:00:00")]
    [TestCase("")]
    [TestCase(null)]
    public void TryParseDateTime_BadText_Fails(string? text)
    {
        Assert.That(ValueFormat.DateAndTime.TryParse(text, out _), Is.False);
    }

    [TestCase("00:00:00", 0)]
    [TestCase("01:30:00", 90 * 60)]
    [TestCase("1.02:00:00", 26 * 3600)]
    [TestCase("10.00:00:05", 10 * 86400 + 5)]
    public void Duration_RoundTrips(string text, long totalSeconds)
    {
        var expected = TimeSpan.FromSeconds(totalSeconds);

        Assert.That(ValueFormat.Duration.TryParse(text, out TimeSpan parsed), Is.True);
        Assert.That(parsed, Is.EqualTo(expected));
        Assert.That(ValueFormat.Duration.Format(expected), Is.EqualTo(text));
    }

    [TestCase("-00:05:00", Description = "negative")]
    [TestCase("00:00:00.5", Description = "fraction of a second")]
    [TestCase("1:2", Description = "too short")]
    [TestCase("abc")]
    [TestCase("")]
    [TestCase(null)]
    public void TryParseDuration_BadText_FailsAndReturnsZero(string? text)
    {
        Assert.That(ValueFormat.Duration.TryParse(text, out TimeSpan parsed), Is.False);
        Assert.That(parsed, Is.EqualTo(TimeSpan.Zero));
    }

    [Test]
    public void AllFormats_IgnoreTheCurrentCulture()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            Assert.That(ValueFormat.Date.Format(new DateTime(2026, 12, 24)), Is.EqualTo("2026-12-24"));
            Assert.That(ValueFormat.Time.Format(new TimeSpan(18, 30, 0)), Is.EqualTo("18:30:00"));
            Assert.That(ValueFormat.DateAndTime.TryParse("2026-12-24T18:30:00", out _), Is.True);
            Assert.That(ValueFormat.Duration.Format(new TimeSpan(1, 2, 0, 0)), Is.EqualTo("1.02:00:00"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
