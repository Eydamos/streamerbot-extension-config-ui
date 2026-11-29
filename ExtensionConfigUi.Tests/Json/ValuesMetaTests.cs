using ExtensionConfigUi.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json;

[TestFixture]
public class ValuesMetaTests
{
    [Test]
    public void TryParse_OurValues_ReadsTheMetadata()
    {
        string json = "{\"$format\":\"1.0.0\",\"$version\":\"1.2.0\",\"$author\":\"anna.subathon\",\"volume\":1}";

        Assert.That(ValuesMeta.TryParse(json, out ValuesMeta? meta), Is.True);
        Assert.That(meta!.Format.ToString(), Is.EqualTo("1.0.0"));
        Assert.That(meta.Version!.ToString(), Is.EqualTo("1.2.0"));
        Assert.That(meta.Author, Is.EqualTo("anna.subathon"));
    }

    [Test]
    public void TryParse_NewerMajorFormat_IsStillRecognized()
    {
        string json = "{\"$format\":\"2.0.0\",\"$author\":\"anna.subathon\"}";

        Assert.That(ValuesMeta.TryParse(json, out ValuesMeta? meta), Is.True);
        Assert.That(meta!.Format.Major, Is.EqualTo(2));
    }

    [TestCase(null, Description = "null")]
    [TestCase("")]
    [TestCase("42")]
    [TestCase("plain text")]
    [TestCase("{\"volume\":1}", Description = "no metadata")]
    [TestCase("{\"$format\":\"1.0.0\"}", Description = "no author")]
    [TestCase("{\"$format\":\"1.0.0\",\"$author\":\"\"}", Description = "empty author")]
    [TestCase("{\"$format\":\"1.0.0\",\"$author\":5}", Description = "author is a number")]
    [TestCase("{\"$format\":\"nope\",\"$author\":\"a.b\"}", Description = "format is no version")]
    [TestCase("{\"$format\":1,\"$author\":\"a.b\"}", Description = "format is a number")]
    [TestCase("{\"$author\":\"a.b\"}", Description = "no format")]
    public void TryParse_ForeignOrBrokenData_IsNotRecognized(string? json)
    {
        Assert.That(ValuesMeta.TryParse(json, out ValuesMeta? meta), Is.False);
        Assert.That(meta, Is.Null);
    }

    [TestCase("{\"$format\":\"1.0.0\",\"$author\":\"a.b\"}", Description = "missing")]
    [TestCase("{\"$format\":\"1.0.0\",\"$version\":\"x\",\"$author\":\"a.b\"}", Description = "no semantic version")]
    [TestCase("{\"$format\":\"1.0.0\",\"$version\":3,\"$author\":\"a.b\"}", Description = "a number")]
    public void TryParse_UnusableVersion_LeavesVersionNull(string json)
    {
        Assert.That(ValuesMeta.TryParse(json, out ValuesMeta? meta), Is.True);
        Assert.That(meta!.Version, Is.Null);
    }

    [Test]
    public void TryRead_WithoutAuthor_StillReadsTheFormat()
    {
        var obj = JObject.Parse("{\"$format\":\"1.0.0\"}");

        Assert.That(ValuesMeta.TryRead(obj, out ValuesMeta? meta), Is.True);
        Assert.That(meta!.Author, Is.Null);
    }

    [Test]
    public void TryRead_WithoutFormat_Fails()
    {
        Assert.That(ValuesMeta.TryRead(new JObject(), out ValuesMeta? meta), Is.False);
        Assert.That(meta, Is.Null);
    }
}
