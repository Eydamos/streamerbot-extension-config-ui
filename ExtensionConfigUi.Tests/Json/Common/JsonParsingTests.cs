using ExtensionConfigUi.Json.Common;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json.Common;

[TestFixture]
public class JsonParsingTests
{
    [Test]
    public void TryParseObject_ValidObject_ParsesIt()
    {
        bool parsed = JsonParsing.TryParseObject("{\"a\":1,\"b\":\"x\"}", out JObject obj, out string error);

        Assert.That(parsed, Is.True);
        Assert.That(error, Is.Empty);
        Assert.That((int)obj["a"]!, Is.EqualTo(1));
    }

    [Test]
    public void TryParseObject_DateStrings_StayStrings()
    {
        bool parsed = JsonParsing.TryParseObject(
            "{\"d\":\"2026-12-24\",\"t\":\"2026-12-24T18:30:00\"}",
            out JObject obj,
            out _
        );

        Assert.That(parsed, Is.True);
        Assert.That(obj["d"]!.Type, Is.EqualTo(JTokenType.String));
        Assert.That((string?)obj["t"], Is.EqualTo("2026-12-24T18:30:00"));
    }

    [Test]
    public void TryParseObject_NumberWithFraction_IsADecimalWithoutLoss()
    {
        bool parsed = JsonParsing.TryParseObject("{\"v\":0.1234567890123456789}", out JObject obj, out _);

        Assert.That(parsed, Is.True);
        Assert.That((decimal)obj["v"]!, Is.EqualTo(0.1234567890123456789m));
    }

    [TestCase(null, Description = "null")]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase("[1,2]", Description = "array")]
    [TestCase("42", Description = "number")]
    [TestCase("\"text\"", Description = "string")]
    [TestCase("null", Description = "null literal")]
    [TestCase("{\"a\":", Description = "truncated")]
    [TestCase("not json")]
    [TestCase("{\"a\":1} x", Description = "text after the object")]
    [TestCase("{\"a\":1}{\"b\":2}", Description = "second object")]
    [TestCase("{\"a\":1,\"a\":2}", Description = "duplicate key")]
    public void TryParseObject_NoSingleObject_FailsWithAnError(string? text)
    {
        bool parsed = JsonParsing.TryParseObject(text, out JObject obj, out string error);

        Assert.That(parsed, Is.False);
        Assert.That(error, Is.Not.Empty);
        Assert.That(obj.Count, Is.EqualTo(0));
    }

    [Test]
    public void TryParseObject_TooDeeplyNested_FailsWithoutThrowing()
    {
        string text = new string('[', 200) + new string(']', 200);
        text = "{\"a\":" + text + "}";

        Assert.That(JsonParsing.TryParseObject(text, out _, out string error), Is.False);
        Assert.That(error, Is.Not.Empty);
    }
}
