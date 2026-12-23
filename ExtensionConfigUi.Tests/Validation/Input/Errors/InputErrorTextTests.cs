using System;
using System.Globalization;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Validation.Input.Errors;

[TestFixture]
public class InputErrorTextTests
{
    private static UiLocalizer English => new(CultureInfo.GetCultureInfo("en-US"));

    private static UiLocalizer German => new(CultureInfo.GetCultureInfo("de-DE"));

    [Test]
    public void Of_HasATextInEveryLanguageForEveryCode()
    {
        foreach (InputErrorCode code in Enum.GetValues(typeof(InputErrorCode)))
        {
            var error = new InputError(code, "k", 1, 2);

            Assert.That(InputErrorText.Of(English, error), Does.Not.StartWith("["), code.ToString());
            Assert.That(InputErrorText.Of(German, error), Does.Not.StartWith("["), code.ToString());
        }
    }

    [Test]
    public void Of_FormatsNumbersInTheCultureOfTheUser()
    {
        var error = new InputError(InputErrorCode.OutOfRange, "k", 0.5m, 2.5m);

        Assert.That(InputErrorText.Of(English, error), Is.EqualTo("Must be between 0.5 and 2.5."));
        Assert.That(InputErrorText.Of(German, error), Is.EqualTo("Muss zwischen 0,5 und 2,5 liegen."));
    }

    [Test]
    public void Of_NamesTheMinimumAndTheMaximum()
    {
        Assert.That(
            InputErrorText.Of(English, new InputError(InputErrorCode.BelowMin, "k", 5)),
            Is.EqualTo("Must be at least 5.")
        );
        Assert.That(
            InputErrorText.Of(German, new InputError(InputErrorCode.AboveMax, "k", 5)),
            Is.EqualTo("Darf höchstens 5 sein.")
        );
    }

    [Test]
    public void Of_ShowsTimesAsHoursAndMinutes()
    {
        var error = new InputError(InputErrorCode.OutOfRange, "k", TimeSpan.FromHours(8), new TimeSpan(20, 30, 0));

        Assert.That(InputErrorText.Of(English, error), Is.EqualTo("Must be between 08:00 and 20:30."));
    }

    [Test]
    public void Of_ShowsLongDurationsInTotalHours()
    {
        var error = new InputError(InputErrorCode.AboveMax, "k", new TimeSpan(1, 6, 0, 0));

        Assert.That(InputErrorText.Of(English, error), Is.EqualTo("Must be at most 30:00."));
    }

    [Test]
    public void Of_ShowsSecondsOnlyIfTheyAreNotZero()
    {
        var error = new InputError(InputErrorCode.AboveMax, "k", new TimeSpan(100, 5, 30));

        Assert.That(InputErrorText.Of(English, error), Is.EqualTo("Must be at most 100:05:30."));
    }

    [Test]
    public void Of_ShowsADateWithoutTimeAndADateTimeWithTime()
    {
        var date = new InputError(InputErrorCode.BelowMin, "k", new DateTime(2026, 12, 24));
        var dateTime = new InputError(InputErrorCode.BelowMin, "k", new DateTime(2026, 12, 24, 18, 30, 0));

        Assert.That(InputErrorText.Of(English, date), Is.EqualTo("Must be at least 12/24/2026."));
        Assert.That(InputErrorText.Of(German, date), Is.EqualTo("Muss mindestens 24.12.2026 sein."));
        Assert.That(InputErrorText.Of(German, dateTime), Does.Contain("24.12.2026 18:30"));
    }

    [Test]
    public void Of_NamesTheStepAndTheStart()
    {
        var error = new InputError(InputErrorCode.NotOnStep, "k", 0.25m, 1m);

        Assert.That(InputErrorText.Of(German, error), Is.EqualTo("Muss zum Schritt 0,25 passen, gezählt ab 1."));
    }

    [Test]
    public void Of_RejectsNullAndAnUnknownCode()
    {
        Assert.Throws<ArgumentNullException>(() => InputErrorText.Of(null!, new InputError(InputErrorCode.Required)));
        Assert.Throws<ArgumentNullException>(() => InputErrorText.Of(English, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            InputErrorText.Of(English, new InputError((InputErrorCode)999))
        );
    }
}
