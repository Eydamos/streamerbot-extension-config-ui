using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Json.ValuesTestData;

namespace ExtensionConfigUi.Tests.Json;

/// <summary>
/// The stored formats of every example: what is written can be read back, for the schema and for the values, with the
/// defaults and with other values. The same checks run once more under a culture with a decimal comma.
/// </summary>
[TestFixture]
public class JsonRoundTripTests
{
    private static ConfigDescription Of(MethodInfo example) =>
        ((ConfigDefinition)example.Invoke(null, null)!).Description;

    /// <summary>A value of the right type that is valid for the field (inside its limits and on its step grid).</summary>
    private static object? Sample(FieldNode field) =>
        field switch
        {
            TextFieldNode text => text.Default ?? "sample",
            IntegerFieldNode integer => integer.Default ?? integer.Min ?? 0L,
            DecimalFieldNode number => number.Default ?? number.Min ?? 0m,
            BoolFieldNode flag => !flag.Default,
            ChoiceFieldNode choice => choice.Default ?? choice.Options[0].Value,
            MultiChoiceFieldNode multi => multi.Default is { Count: > 0 }
                ? multi.Default
                : new List<string> { multi.Options[0].Value },
            TimeFieldNode time => time.Default ?? time.Min ?? new TimeSpan(9, 0, 0),
            DateFieldNode date => date.Default ?? date.Min ?? new DateTime(2026, 6, 1),
            DateTimeFieldNode dateTime => dateTime.Default ?? dateTime.Min ?? new DateTime(2026, 6, 1, 9, 0, 0),
            DurationFieldNode duration => duration.Default ?? duration.Min ?? TimeSpan.FromMinutes(5),
            _ => throw new InvalidOperationException("Unknown field type " + field.GetType().Name + "."),
        };

    private static string Format(object? value) =>
        value switch
        {
            null => "null",
            IReadOnlyList<string> list => "[" + string.Join(",", list) + "]",
            DateTime date => date.Ticks.ToString(CultureInfo.InvariantCulture),
            // 0m and 0.0m are the same number, only the written scale differs.
            decimal number => (number / 1.0000000000000000000000000000m).ToString(CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };

    private static string Dump(ConfigValues values) =>
        string.Join("\n", values.Description.Fields().Select(field => field.Key + "=" + Format(values[field.Key])));

    private static ConfigValues Sampled(ConfigDescription description, bool emptyOptionals)
    {
        var pairs = new List<KeyValuePair<string, object?>>();
        foreach (FieldNode field in description.Fields())
        {
            object? value = emptyOptionals && !field.Required ? null : Sample(field);
            pairs.Add(new KeyValuePair<string, object?>(field.Key, value));
        }

        return new ConfigValues(description, pairs);
    }

    private static void AssertSchemaRoundTrip(ConfigDescription original)
    {
        string json = SchemaWriter.Write(original);

        SchemaReadResult result = SchemaReader.Read(json);

        Assert.That(result.Status, Is.EqualTo(SchemaReadStatus.Ok), result.Message);
        Assert.That(ModelDump.Of(result.Description!), Is.EqualTo(ModelDump.Of(original)));
        Assert.That(SchemaWriter.Write(result.Description!), Is.EqualTo(json));
    }

    private static void AssertValuesRoundTrip(ConfigDescription description)
    {
        // Defaults. A required field without a default is empty and is reported when it is read, by design.
        var defaults = ConfigValues.Defaults(description);
        ValuesReadResult readDefaults = ValuesReader.Read(ValuesWriter.Write(defaults), description);
        var emptyRequired = description
            .Fields()
            .Where(field => field.Required && defaults[field.Key] is null)
            .Select(field => ConfigWarningCode.InvalidValue + ":" + field.Key)
            .ToList();

        Assert.That(readDefaults.Status, Is.EqualTo(ValuesReadStatus.Ok));
        Assert.That(Warnings(readDefaults), Is.EqualTo(emptyRequired));
        Assert.That(Dump(readDefaults.Values), Is.EqualTo(Dump(defaults)));

        // Other values, with the optional fields filled and then emptied.
        foreach (bool emptyOptionals in new[] { false, true })
        {
            ConfigValues values = Sampled(description, emptyOptionals);
            ValuesReadResult read = ValuesReader.Read(ValuesWriter.Write(values), description);

            Assert.That(read.Status, Is.EqualTo(ValuesReadStatus.Ok));
            AssertNoWarnings(read);
            Assert.That(Dump(read.Values), Is.EqualTo(Dump(values)));
            Assert.That(ValuesWriter.Write(read.Values), Is.EqualTo(ValuesWriter.Write(values)));
        }
    }

    [TestCaseSource(typeof(ValuesTestData), nameof(Examples))]
    public void Schema_OfAnExample_SurvivesWritingAndReading(MethodInfo example)
    {
        AssertSchemaRoundTrip(Of(example));
    }

    [TestCaseSource(typeof(ValuesTestData), nameof(Examples))]
    public void Values_OfAnExample_SurviveWritingAndReading(MethodInfo example)
    {
        AssertValuesRoundTrip(Of(example));
    }

    [TestCaseSource(typeof(ValuesTestData), nameof(Examples))]
    [SetCulture("de-DE")]
    [SetUICulture("de-DE")]
    public void BothFormats_OfAnExample_SurviveUnderACultureWithADecimalComma(MethodInfo example)
    {
        ConfigDescription description = Of(example);

        AssertSchemaRoundTrip(description);
        AssertValuesRoundTrip(description);
    }

    [Test]
    public void BothFormats_OfTheDescriptionWithEveryFieldType_SurviveWritingAndReading()
    {
        AssertSchemaRoundTrip(Description);
        AssertValuesRoundTrip(Description);
    }

    [Test]
    [SetCulture("de-DE")]
    public void BothFormats_OfTheDescriptionWithEveryFieldType_SurviveUnderACultureWithADecimalComma()
    {
        AssertSchemaRoundTrip(Description);
        AssertValuesRoundTrip(Description);
    }

    [Test]
    public void ValuesAndSchema_OfOneDescription_AgreeOnTheOwnerAndTheVersion()
    {
        string schema = SchemaWriter.Write(Description);
        string values = ValuesWriter.Write(ConfigValues.Defaults(Description));

        Assert.That(JsonMeta.TryRead(JObject.Parse(values), out JsonMeta? meta), Is.True);
        Assert.That(schema, Does.Contain("\"$author\":\"" + meta!.Author + "\""));
        Assert.That(schema, Does.Contain("\"$version\":\"" + meta.Version + "\""));
        Assert.That(schema, Does.Contain("\"$format\":\"" + meta.Format + "\""));
    }

    [Test]
    public void Values_ReadAgainstTheSchemaThatWasStoredWithThem_NeedNoOriginalDescription()
    {
        // The reader of another action only has the two stored texts.
        string schema = SchemaWriter.Write(Description);
        string values = ValuesWriter.Write(Sampled(Description, emptyOptionals: false));

        ConfigDescription fromSchema = SchemaReader.Read(schema).Description!;
        ValuesReadResult read = ValuesReader.Read(values, fromSchema);

        Assert.That(read.Status, Is.EqualTo(ValuesReadStatus.Ok));
        AssertNoWarnings(read);
        Assert.That(Dump(read.Values), Is.EqualTo(Dump(Sampled(fromSchema, emptyOptionals: false))));
    }
}
