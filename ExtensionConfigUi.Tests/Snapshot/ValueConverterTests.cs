using System;
using System.Globalization;
using System.Threading;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Snapshot;
using ExtensionConfigUi.Tests.Json;
using ExtensionConfigUi.Text;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Snapshot;

[TestFixture]
public class ValueConverterTests
{
    private static readonly string[] _both = { "a", "b" };

    private static FieldNode Field(string key) => (FieldNode)ValuesTestData.Description.FindByKey(key)!;

    [Test]
    public void EnsureReadableAs_EveryNumberTypeOnAnIntegerAndADecimalField_Passes()
    {
        foreach (string key in new[] { "count", "volume" })
        {
            FieldNode field = Field(key);
            Assert.DoesNotThrow(
                () =>
                {
                    ValueConverter.EnsureReadableAs<long>(field);
                    ValueConverter.EnsureReadableAs<int>(field);
                    ValueConverter.EnsureReadableAs<short>(field);
                    ValueConverter.EnsureReadableAs<byte>(field);
                    ValueConverter.EnsureReadableAs<sbyte>(field);
                    ValueConverter.EnsureReadableAs<ulong>(field);
                    ValueConverter.EnsureReadableAs<uint>(field);
                    ValueConverter.EnsureReadableAs<ushort>(field);
                    ValueConverter.EnsureReadableAs<decimal>(field);
                    ValueConverter.EnsureReadableAs<double>(field);
                    ValueConverter.EnsureReadableAs<float>(field);
                },
                "field " + key
            );
        }
    }

    [Test]
    public void EnsureReadableAs_TheOneTypeOfEveryOtherField_Passes()
    {
        Assert.DoesNotThrow(() =>
        {
            ValueConverter.EnsureReadableAs<bool>(Field("enabled"));
            ValueConverter.EnsureReadableAs<bool>(Field("g_on"));
            ValueConverter.EnsureReadableAs<string>(Field("greeting"));
            ValueConverter.EnsureReadableAs<string>(Field("mode"));
            ValueConverter.EnsureReadableAs<string[]>(Field("tags"));
            ValueConverter.EnsureReadableAs<TimeSpan>(Field("start"));
            ValueConverter.EnsureReadableAs<TimeSpan>(Field("cooldown"));
            ValueConverter.EnsureReadableAs<DateTime>(Field("day"));
            ValueConverter.EnsureReadableAs<DateTime>(Field("when"));
        });
    }

    [Test]
    public void EnsureReadableAs_AnyOtherCombination_ThrowsWithFieldAndKind()
    {
        ConfigTypeException exception = Assert.Throws<ConfigTypeException>(() =>
            ValueConverter.EnsureReadableAs<int>(Field("greeting"))
        )!;

        Assert.That(exception.Message, Is.EqualTo("The field 'greeting' is a text field, it cannot be read as Int32."));
    }

    [TestCase("count", typeof(string))]
    [TestCase("volume", typeof(bool))]
    [TestCase("enabled", typeof(int))]
    [TestCase("mode", typeof(int))]
    [TestCase("tags", typeof(string))]
    [TestCase("start", typeof(DateTime))]
    [TestCase("cooldown", typeof(long))]
    [TestCase("day", typeof(TimeSpan))]
    [TestCase("when", typeof(string))]
    [TestCase("count", typeof(int?))]
    [TestCase("count", typeof(char))]
    public void EnsureReadableAs_ForbiddenCombination_Throws(string key, Type type)
    {
        Assert.Throws<ConfigTypeException>(() => ValueConverter.EnsureReadableAs(Field(key), type));
    }

    [Test]
    public void EnsureReadableAs_UnknownFieldType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => ValueConverter.EnsureReadableAs<string>(new UnknownField()));
    }

    [Test]
    public void Convert_WithATypeTheFieldDoesNotAllow_Throws()
    {
        Assert.Throws<ConfigTypeException>(() => ValueConverter.Convert<string>(Field("count"), 7L));
    }

    [Test]
    public void Convert_IntegerToLongDecimalDoubleAndFloat_KeepsTheValue()
    {
        FieldNode field = Field("count");

        Assert.That(ValueConverter.Convert<long>(field, 7L), Is.EqualTo(7L));
        Assert.That(ValueConverter.Convert<decimal>(field, 7L), Is.EqualTo(7m));
        Assert.That(ValueConverter.Convert<double>(field, 7L), Is.EqualTo(7d));
        Assert.That(ValueConverter.Convert<float>(field, 7L), Is.EqualTo(7f));
    }

    [Test]
    public void Convert_IntegerThatFits_ReturnsTheSmallerType()
    {
        FieldNode field = Field("count");

        Assert.That(ValueConverter.Convert<int>(field, 7L), Is.EqualTo(7));
        Assert.That(ValueConverter.Convert<short>(field, 7L), Is.EqualTo((short)7));
        Assert.That(ValueConverter.Convert<byte>(field, 255L), Is.EqualTo((byte)255));
        Assert.That(ValueConverter.Convert<sbyte>(field, -128L), Is.EqualTo((sbyte)-128));
        Assert.That(ValueConverter.Convert<ushort>(field, 65535L), Is.EqualTo((ushort)65535));
        Assert.That(ValueConverter.Convert<uint>(field, 4294967295L), Is.EqualTo(4294967295u));
        Assert.That(ValueConverter.Convert<ulong>(field, 7L), Is.EqualTo(7ul));
    }

    [TestCase(2147483648L)]
    [TestCase(-2147483649L)]
    public void Convert_IntegerOutsideTheRangeOfInt_ThrowsWithFieldAndValue(long value)
    {
        ConfigTypeException exception = Assert.Throws<ConfigTypeException>(() =>
            ValueConverter.Convert<int>(Field("count"), value)
        )!;

        Assert.That(
            exception.Message,
            Does.Contain("'count'").And.Contain(value.ToString(CultureInfo.InvariantCulture))
        );
    }

    [Test]
    public void Convert_IntegerOutsideTheRangeOfTheTarget_Throws()
    {
        Assert.Throws<ConfigTypeException>(() => ValueConverter.Convert<ulong>(Field("count"), -1L));
        Assert.Throws<ConfigTypeException>(() => ValueConverter.Convert<byte>(Field("count"), 256L));
    }

    [Test]
    public void Convert_DecimalToDoubleAndFloat_Rounds()
    {
        FieldNode field = Field("volume");

        Assert.That(ValueConverter.Convert<decimal>(field, 0.1m), Is.EqualTo(0.1m));
        Assert.That(ValueConverter.Convert<double>(field, 0.1m), Is.EqualTo(0.1d));
        Assert.That(ValueConverter.Convert<float>(field, 0.1m), Is.EqualTo(0.1f));
    }

    [Test]
    public void Convert_WholeDecimalToIntegerTypes_Works()
    {
        FieldNode field = Field("volume");

        Assert.That(ValueConverter.Convert<int>(field, 2.0m), Is.EqualTo(2));
        Assert.That(ValueConverter.Convert<long>(field, 2.00m), Is.EqualTo(2L));
    }

    [Test]
    public void Convert_DecimalWithFractionToInteger_ThrowsNotWhole()
    {
        ConfigTypeException exception = Assert.Throws<ConfigTypeException>(() =>
            ValueConverter.Convert<int>(Field("volume"), 2.5m)
        )!;

        Assert.That(exception.Message, Does.Contain("not a whole number").And.Contain("'volume'"));
    }

    [Test]
    public void Convert_WholeDecimalOutsideTheRange_Throws()
    {
        Assert.Throws<ConfigTypeException>(() => ValueConverter.Convert<int>(Field("volume"), 3000000000m));
    }

    [Test]
    public void Convert_UnderGermanCulture_StaysTheSame()
    {
        CultureInfo old = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

            Assert.That(ValueConverter.Convert<double>(Field("volume"), 0.5m), Is.EqualTo(0.5d));
            Assert.That(ValueConverter.Convert<int>(Field("count"), 1234L), Is.EqualTo(1234));
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = old;
        }
    }

    [Test]
    public void Convert_OtherTypes_ReturnTheStoredValue()
    {
        var day = new DateTime(2026, 12, 24);

        Assert.That(ValueConverter.Convert<bool>(Field("enabled"), true), Is.True);
        Assert.That(ValueConverter.Convert<string>(Field("greeting"), "Hi"), Is.EqualTo("Hi"));
        Assert.That(
            ValueConverter.Convert<TimeSpan>(Field("start"), TimeSpan.FromHours(2)),
            Is.EqualTo(TimeSpan.FromHours(2))
        );
        Assert.That(ValueConverter.Convert<DateTime>(Field("day"), day), Is.EqualTo(day));
    }

    [Test]
    public void Convert_MultipleChoice_ReturnsAnArrayCopy()
    {
        string[] result = ValueConverter.Convert<string[]>(Field("tags"), _both);

        Assert.That(result, Is.EqualTo(_both).And.Not.SameAs(_both));
    }

    private sealed class UnknownField : FieldNode
    {
        public UnknownField()
            : base("x", LocalizedText.Empty, null, false) { }
    }
}
