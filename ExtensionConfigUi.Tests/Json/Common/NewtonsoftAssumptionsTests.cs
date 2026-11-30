using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json.Common;

/// <summary>
/// Guards what the JSON code relies on in the Newtonsoft.Json that Streamer.bot ships. If a host update changes one of
/// these, the test fails here and not somewhere in the stored formats.
/// </summary>
[TestFixture]
public class NewtonsoftAssumptionsTests
{
    private static JObject Load(string json, JsonLoadSettings? loadSettings = null)
    {
        using var reader = new JsonTextReader(new StringReader(json))
        {
            DateParseHandling = DateParseHandling.None,
            FloatParseHandling = FloatParseHandling.Decimal,
        };
        return JObject.Load(reader, loadSettings);
    }

    [Test]
    public void Load_WithDateParseHandlingNone_KeepsDateStringsAsStrings()
    {
        JObject obj = Load("{\"d\":\"2026-12-24\",\"t\":\"2026-12-24T18:30:00\"}");

        Assert.That(obj["d"]!.Type, Is.EqualTo(JTokenType.String));
        Assert.That(obj["t"]!.Type, Is.EqualTo(JTokenType.String));
        Assert.That((string?)obj["t"], Is.EqualTo("2026-12-24T18:30:00"));
    }

    [Test]
    public void Load_WithFloatParseHandlingDecimal_KeepsDecimalPrecision()
    {
        JObject obj = Load("{\"v\":0.1234567890123456789,\"i\":2,\"f\":2.0}");

        Assert.That(obj["v"]!.Type, Is.EqualTo(JTokenType.Float));
        Assert.That((decimal)obj["v"]!, Is.EqualTo(0.1234567890123456789m));
        Assert.That(obj["i"]!.Type, Is.EqualTo(JTokenType.Integer));
        Assert.That(obj["f"]!.Type, Is.EqualTo(JTokenType.Float));
    }

    [Test]
    public void Load_WithDuplicatePropertyNameHandlingError_ThrowsOnDuplicateKeys()
    {
        var settings = new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error };

        Assert.Throws<JsonReaderException>(() => Load("{\"a\":1,\"a\":2}", settings));
    }

    [Test]
    public void Load_WithTrailingText_LeavesItUnreadAfterTheObject()
    {
        using var reader = new JsonTextReader(new StringReader("{\"a\":1} x"));
        JObject.Load(reader);

        // The caller checks this to reject text after the object.
        Assert.Throws<JsonReaderException>(() => reader.Read());
    }

    [Test]
    public void ToString_WithFormattingNone_IsCompactAndKeepsTheInsertionOrder()
    {
        var obj = new JObject { ["b"] = 1m, ["a"] = "x" };

        Assert.That(obj.ToString(Formatting.None), Is.EqualTo("{\"b\":1.0,\"a\":\"x\"}"));
    }
}
