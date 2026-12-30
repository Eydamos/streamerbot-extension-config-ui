using System;
using System.Collections.Generic;
using System.Globalization;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Values;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Json.ValuesTestData;

namespace ExtensionConfigUi.Tests.Json.Values;

[TestFixture]
public class ValuesReaderTests
{
    [TestCase(null, Description = "null")]
    [TestCase("")]
    [TestCase("   ")]
    public void Read_NothingStored_IsMissingWithDefaultsAndNoWarning(string? text)
    {
        ValuesReadResult result = Read(text);

        Assert.That(result.Status, Is.EqualTo(ValuesReadStatus.Missing));
        Assert.That(result.Values["greeting"], Is.EqualTo("Hello"));
        Assert.That(result.Meta, Is.Null);
        AssertNoWarnings(result);
    }

    [Test]
    public void Read_KeysThatAreNotStored_AreMissingKeys()
    {
        ValuesReadResult result = Read("{" + Header + ",\"greeting\":\"Hi\",\"note\":null}");

        Assert.That(result.MissingKeys, Does.Not.Contain("greeting"));
        Assert.That(result.MissingKeys, Does.Not.Contain("note"), "an explicit null is stored");
        Assert.That(result.MissingKeys, Does.Contain("count").And.Contain("g_on"));
    }

    [TestCase(null, Description = "nothing stored")]
    [TestCase("not json")]
    [TestCase("{\"$format\":\"9.0.0\",\"$author\":\"anna.demo\"}", Description = "newer format")]
    public void Read_NoValuesRead_HasNoMissingKeys(string? text)
    {
        Assert.That(Read(text).MissingKeys, Is.Empty);
    }

    [TestCase("not json")]
    [TestCase("[1,2]")]
    [TestCase("42")]
    [TestCase("{\"a\":1,\"a\":2}", Description = "duplicate key")]
    [TestCase("{\"greeting\":\"Hi\"}", Description = "no $format")]
    [TestCase("{\"$format\":\"x\",\"$author\":\"a.b\"}", Description = "format is no version")]
    [TestCase("{\"$format\":1,\"$author\":\"a.b\"}", Description = "format is a number")]
    [TestCase("{\"$format\":\"0.9.0\",\"$author\":\"a.b\"}", Description = "older major")]
    public void Read_NotOurFormat_IsUnreadableWithDefaultsAndOneWarning(string text)
    {
        ValuesReadResult result = Read(text);

        Assert.That(result.Status, Is.EqualTo(ValuesReadStatus.Unreadable));
        Assert.That(result.Values["greeting"], Is.EqualTo("Hello"));
        AssertOnlyWarning(result, ConfigWarningCode.UnreadableValues, null);
    }

    [Test]
    public void Read_NewerMajorFormat_IsNotReadAndGivesTheDefaults()
    {
        ValuesReadResult result = Read("{\"$format\":\"2.0.0\",\"$author\":\"anna.demo\",\"greeting\":\"Hi\"}");

        Assert.That(result.Status, Is.EqualTo(ValuesReadStatus.NewerFormat));
        Assert.That(result.Values["greeting"], Is.EqualTo("Hello"));
        Assert.That(result.Meta!.Format.Major, Is.EqualTo(2));
        AssertNoWarnings(result);
    }

    [Test]
    public void Read_NewerMinorFormat_IsReadNormally()
    {
        ValuesReadResult result = Read(
            "{\"$format\":\"1.7.0\",\"$version\":\"1.2.0\",\"$author\":\"anna.demo\",\"count\":6}"
        );

        Assert.That(result.Status, Is.EqualTo(ValuesReadStatus.Ok));
        Assert.That(result.Values["count"], Is.EqualTo(6L));
        AssertNoWarnings(result);
    }

    [Test]
    public void Read_OurValues_ReturnsTheMetadata()
    {
        ValuesReadResult result = Read(Stored());

        Assert.That(result.Status, Is.EqualTo(ValuesReadStatus.Ok));
        Assert.That(result.Meta!.Author, Is.EqualTo("anna.demo"));
        Assert.That(result.Meta.Version!.ToString(), Is.EqualTo("1.2.0"));
        AssertNoWarnings(result);
    }

    [TestCase("{\"$format\":\"1.0.0\",\"$author\":\"anna.demo\"}", Description = "no version")]
    [TestCase(
        "{\"$format\":\"1.0.0\",\"$version\":\"abc\",\"$author\":\"anna.demo\"}",
        Description = "no semantic version"
    )]
    [TestCase("{\"$format\":\"1.0.0\",\"$version\":2,\"$author\":\"anna.demo\"}", Description = "a number")]
    public void Read_VersionMissingOrInvalid_WarnsAndReadsTheValues(string text)
    {
        ValuesReadResult result = Read(text);

        Assert.That(result.Status, Is.EqualTo(ValuesReadStatus.Ok));
        Assert.That(result.Meta!.Version, Is.Null);
        AssertOnlyWarning(result, ConfigWarningCode.VersionUnknown, null);
    }

    [Test]
    public void Read_MissingKeysAndUnknownKeys_GiveDefaultsAndIgnoreTheUnknown()
    {
        ValuesReadResult result = ReadFields("\"count\":6,\"removed\":\"x\",\"$other\":1");

        Assert.That(result.Values["count"], Is.EqualTo(6L));
        Assert.That(result.Values["greeting"], Is.EqualTo("Hello"));
        Assert.That(result.Values.All.ContainsKey("removed"), Is.False);
        AssertNoWarnings(result);
    }

    [Test]
    public void Read_NullInAnOptionalField_StaysEmptyEvenWithADefault()
    {
        ValuesReadResult result = ReadFields("\"nick\":null,\"note\":null,\"plain\":null,\"extras\":null");

        Assert.That(result.Values["nick"], Is.Null);
        Assert.That(result.Values["note"], Is.Null);
        AssertNoWarnings(result);
    }

    [TestCase("greeting", "Hello")]
    [TestCase("count", 4L)]
    [TestCase("enabled", true)]
    [TestCase("mode", "fast")]
    public void Read_NullInARequiredField_UsesTheDefaultAndWarns(string key, object expected)
    {
        ValuesReadResult result = ReadFields("\"" + key + "\":null");

        Assert.That(result.Values[key], Is.EqualTo(expected));
        AssertOnlyWarning(result, ConfigWarningCode.InvalidValue, key);
    }

    [TestCase("greeting", "5")]
    [TestCase("greeting", "true")]
    [TestCase("count", "\"4\"")]
    [TestCase("count", "2.0", Description = "a fraction token for an integer")]
    [TestCase("count", "99999999999999999999", Description = "too big for long")]
    [TestCase("count", "true")]
    [TestCase("volume", "\"x\"")]
    [TestCase("volume", "[]")]
    [TestCase("enabled", "\"yes\"")]
    [TestCase("enabled", "1")]
    [TestCase("mode", "5")]
    [TestCase("mode", "\"nope\"", Description = "no longer an option")]
    [TestCase("plain", "\"three\"")]
    [TestCase("tags", "\"a\"")]
    [TestCase("tags", "[1]")]
    [TestCase("tags", "[\"a\",null]")]
    [TestCase("tags", "{}")]
    [TestCase("start", "\"25:00:00\"")]
    [TestCase("start", "\"18:30\"")]
    [TestCase("start", "18")]
    [TestCase("day", "\"2026-12-24T10:00:00\"")]
    [TestCase("day", "\"24.12.2026\"")]
    [TestCase("when", "\"2026-12-24\"")]
    [TestCase("when", "\"2026-12-24T18:30:00Z\"")]
    [TestCase("cooldown", "\"-00:05:00\"", Description = "negative")]
    [TestCase("cooldown", "\"abc\"")]
    [TestCase("g_on", "\"yes\"")]
    public void Read_WrongTypeOrFormat_UsesTheDefaultAndWarns(string key, string jsonValue)
    {
        ValuesReadResult result = ReadFields("\"" + key + "\":" + jsonValue);
        var defaults = ConfigValues.Defaults(Description);

        if (defaults[key] is IReadOnlyList<string> list)
        {
            Assert.That((IReadOnlyList<string>)result.Values[key]!, Is.EqualTo(list));
        }
        else
        {
            Assert.That(result.Values[key], Is.EqualTo(defaults[key]));
        }

        AssertOnlyWarning(result, ConfigWarningCode.InvalidValue, key);
    }

    [Test]
    public void Read_IntegerForADecimalField_IsAccepted()
    {
        ValuesReadResult result = ReadFields("\"volume\":1,\"precise\":3");

        Assert.That(result.Values["volume"], Is.EqualTo(1m));
        Assert.That(result.Values["precise"], Is.EqualTo(3m));
        AssertNoWarnings(result);
    }

    [Test]
    public void Read_Decimal_KeepsFullPrecision()
    {
        ValuesReadResult result = ReadFields("\"precise\":0.1234567890123456789");

        Assert.That(result.Values["precise"], Is.EqualTo(0.1234567890123456789m));
    }

    [TestCase("count", "12", Description = "above the maximum")]
    [TestCase("count", "-2", Description = "below the minimum")]
    [TestCase("count", "3", Description = "off the step grid")]
    [TestCase("volume", "1.5")]
    [TestCase("volume", "0.35", Description = "off the step grid")]
    [TestCase("start", "\"07:00:00\"")]
    [TestCase("start", "\"22:30:00\"")]
    [TestCase("start", "\"18:30:30\"", Description = "seconds")]
    [TestCase("day", "\"2025-12-31\"")]
    [TestCase("day", "\"2027-01-01\"")]
    [TestCase("when", "\"2027-01-01T00:00:00\"")]
    [TestCase("when", "\"2026-06-07T08:09:10\"", Description = "seconds")]
    [TestCase("cooldown", "\"00:00:30\"", Description = "below the minimum")]
    [TestCase("cooldown", "\"1.02:00:00\"", Description = "days without AllowDays")]
    public void Read_ValueOutsideTheLimits_IsKeptWithAWarning(string key, string jsonValue)
    {
        ValuesReadResult result = ReadFields("\"" + key + "\":" + jsonValue);

        AssertOnlyWarning(result, ConfigWarningCode.ValueOutOfRange, key);
        Assert.That(result.Values[key], Is.Not.EqualTo(ConfigValues.Defaults(Description)[key]));
    }

    [TestCase("count", "0")]
    [TestCase("count", "10")]
    [TestCase("count", "6")]
    [TestCase("volume", "0")]
    [TestCase("volume", "1")]
    [TestCase("volume", "0.3")]
    [TestCase("start", "\"08:00:00\"")]
    [TestCase("start", "\"22:00:00\"")]
    [TestCase("day", "\"2026-01-01\"")]
    [TestCase("day", "\"2026-12-31\"")]
    [TestCase("when", "\"2026-01-01T00:00:00\"")]
    [TestCase("when", "\"2026-12-31T23:59:00\"")]
    [TestCase("cooldown", "\"00:01:00\"")]
    [TestCase("cooldown", "\"00:23:59\"")]
    public void Read_ValueOnTheLimits_HasNoWarning(string key, string jsonValue)
    {
        AssertNoWarnings(ReadFields("\"" + key + "\":" + jsonValue));
    }

    [Test]
    public void Read_DurationAboveTheMaximum_WarnsAboutTheMaximumAndAboutTheDays()
    {
        ValuesReadResult result = ReadFields("\"cooldown\":\"101.00:00:00\"");

        Assert.That(
            Warnings(result),
            Is.EqualTo(new List<string> { "ValueOutOfRange:cooldown", "ValueOutOfRange:cooldown" })
        );
        Assert.That(result.Values["cooldown"], Is.EqualTo(TimeSpan.FromDays(101)));
    }

    [Test]
    public void Read_MultiChoice_RemovesOptionsThatNoLongerExistAndWarns()
    {
        ValuesReadResult result = ReadFields("\"tags\":[\"c\",\"gone\",\"a\",\"old\"]");

        Assert.That((IReadOnlyList<string>)result.Values["tags"]!, Is.EqualTo(Strs("a", "c")), "option order");
        AssertOnlyWarning(result, ConfigWarningCode.OptionRemoved, "tags");
        Assert.That(result.Warnings[0].Message, Does.Contain("'gone'").And.Contain("'old'"));
        Assert.That(string.Join("|", result.Warnings[0].Args), Is.EqualTo("gone|old"));
    }

    [Test]
    public void Read_MultiChoice_MergesDuplicates()
    {
        ValuesReadResult result = ReadFields("\"tags\":[\"b\",\"b\"]");

        Assert.That((IReadOnlyList<string>)result.Values["tags"]!, Is.EqualTo(Strs("b")));
        AssertNoWarnings(result);
    }

    [Test]
    public void Read_MultiChoiceAllOptionsGone_RequiredFieldGetsItsDefault()
    {
        ValuesReadResult result = ReadFields("\"tags\":[\"gone\"]");

        Assert.That((IReadOnlyList<string>)result.Values["tags"]!, Is.EqualTo(Strs("a")));
        AssertOnlyWarning(result, ConfigWarningCode.OptionRemoved, "tags");
    }

    [Test]
    public void Read_MultiChoiceAllOptionsGone_OptionalFieldBecomesEmpty()
    {
        ValuesReadResult result = ReadFields("\"extras\":[\"gone\"]");

        Assert.That(result.Values["extras"], Is.Null);
        AssertOnlyWarning(result, ConfigWarningCode.OptionRemoved, "extras");
    }

    [Test]
    public void Read_EmptyListInAnOptionalMultiChoice_IsEmptyWithoutWarning()
    {
        ValuesReadResult result = ReadFields("\"extras\":[]");

        Assert.That(result.Values["extras"], Is.Null);
        AssertNoWarnings(result);
    }

    [Test]
    public void Read_EmptyListInARequiredMultiChoice_UsesTheDefaultAndWarns()
    {
        ValuesReadResult result = ReadFields("\"tags\":[]");

        Assert.That((IReadOnlyList<string>)result.Values["tags"]!, Is.EqualTo(Strs("a")));
        AssertOnlyWarning(result, ConfigWarningCode.InvalidValue, "tags");
    }

    [Test]
    public void Read_MultiChoiceAboveTheMaximum_IsKeptWithAWarning()
    {
        ValuesReadResult result = ReadFields("\"tags\":[\"a\",\"b\",\"c\"]");

        Assert.That((IReadOnlyList<string>)result.Values["tags"]!, Is.EqualTo(Strs("a", "b", "c")));
        AssertOnlyWarning(result, ConfigWarningCode.ValueOutOfRange, "tags");
    }

    [Test]
    public void Read_MultiChoiceOnTheLimits_HasNoWarning()
    {
        AssertNoWarnings(ReadFields("\"tags\":[\"a\"]"));
        AssertNoWarnings(ReadFields("\"tags\":[\"a\",\"b\"]"));
    }

    [Test]
    public void Read_GroupSwitchAndGroupFields_AreReadLikeAnyField()
    {
        ValuesReadResult result = ReadFields("\"g_on\":false,\"g_text\":\"kept\"");

        Assert.That(result.Values["g_on"], Is.EqualTo(false));
        Assert.That(result.Values["g_text"], Is.EqualTo("kept"));
    }

    [Test]
    public void Read_Text_IsNotChanged()
    {
        ValuesReadResult result = ReadFields("\"greeting\":\"  spaced  \",\"note\":\"\"");

        Assert.That(result.Values["greeting"], Is.EqualTo("  spaced  "));
        Assert.That(result.Values["note"], Is.EqualTo(""));
        AssertNoWarnings(result);
    }

    [Test]
    public void Read_SeveralProblems_AreReportedInFieldOrder()
    {
        ValuesReadResult result = ReadFields(
            "\"start\":\"07:00:00\",\"count\":\"x\",\"greeting\":5,\"cooldown\":\"x\""
        );

        Assert.That(
            Warnings(result),
            Is.EqualTo(
                new List<string>
                {
                    "InvalidValue:greeting",
                    "InvalidValue:count",
                    "ValueOutOfRange:start",
                    "InvalidValue:cooldown",
                }
            )
        );
    }

    [Test]
    public void Read_VersionWarning_ComesBeforeTheFieldWarnings()
    {
        ValuesReadResult result = Read("{\"$format\":\"1.0.0\",\"$author\":\"anna.demo\",\"count\":\"x\"}");

        Assert.That(Warnings(result), Is.EqualTo(new List<string> { "VersionUnknown:", "InvalidValue:count" }));
    }

    [Test]
    public void Read_IgnoresTheCurrentCulture()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            ValuesReadResult result = ReadFields("\"volume\":0.3,\"day\":\"2026-12-24\",\"start\":\"18:30:00\"");

            Assert.That(result.Values["volume"], Is.EqualTo(0.3m));
            Assert.That(result.Values["day"], Is.EqualTo(new DateTime(2026, 12, 24)));
            AssertNoWarnings(result);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
