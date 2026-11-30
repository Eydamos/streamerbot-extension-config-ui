using ExtensionConfigUi.Json.Common;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json.Common;

[TestFixture]
public class JsonMetaTests
{
    [Test]
    public void TryRead_OurValues_ReadsTheMetadata()
    {
        var obj = JObject.Parse(
            "{\"$format\":\"1.0.0\",\"$version\":\"1.2.0\",\"$author\":\"anna.subathon\",\"volume\":1}"
        );

        Assert.That(JsonMeta.TryRead(obj, out JsonMeta? meta), Is.True);
        Assert.That(meta!.Format.ToString(), Is.EqualTo("1.0.0"));
        Assert.That(meta.Version!.ToString(), Is.EqualTo("1.2.0"));
        Assert.That(meta.Author, Is.EqualTo("anna.subathon"));
    }

    [Test]
    public void TryRead_NewerMajorFormat_IsStillRead()
    {
        var obj = JObject.Parse("{\"$format\":\"2.0.0\",\"$author\":\"anna.subathon\"}");

        Assert.That(JsonMeta.TryRead(obj, out JsonMeta? meta), Is.True);
        Assert.That(meta!.Format.Major, Is.EqualTo(2));
    }

    [TestCase("{\"volume\":1}", Description = "no metadata")]
    [TestCase("{\"$author\":\"a.b\"}", Description = "no format")]
    [TestCase("{\"$format\":\"nope\",\"$author\":\"a.b\"}", Description = "format is no version")]
    [TestCase("{\"$format\":1,\"$author\":\"a.b\"}", Description = "format is a number")]
    public void TryRead_NoUsableFormat_Fails(string json)
    {
        Assert.That(JsonMeta.TryRead(JObject.Parse(json), out JsonMeta? meta), Is.False);
        Assert.That(meta, Is.Null);
    }

    [TestCase("{\"$format\":\"1.0.0\",\"$author\":\"a.b\"}", Description = "missing")]
    [TestCase("{\"$format\":\"1.0.0\",\"$version\":\"x\",\"$author\":\"a.b\"}", Description = "no semantic version")]
    [TestCase("{\"$format\":\"1.0.0\",\"$version\":3,\"$author\":\"a.b\"}", Description = "a number")]
    public void TryRead_UnusableVersion_LeavesVersionNull(string json)
    {
        Assert.That(JsonMeta.TryRead(JObject.Parse(json), out JsonMeta? meta), Is.True);
        Assert.That(meta!.Version, Is.Null);
    }

    [TestCase("{\"$format\":\"1.0.0\"}", Description = "missing")]
    [TestCase("{\"$format\":\"1.0.0\",\"$author\":\"\"}", Description = "empty")]
    [TestCase("{\"$format\":\"1.0.0\",\"$author\":5}", Description = "a number")]
    public void TryRead_NoTextAuthor_StillReadsTheFormat(string json)
    {
        Assert.That(JsonMeta.TryRead(JObject.Parse(json), out JsonMeta? meta), Is.True);
        Assert.That(meta!.Author, Is.Null);
    }
}
