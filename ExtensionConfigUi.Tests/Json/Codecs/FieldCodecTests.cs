using System;
using System.Linq;
using ExtensionConfigUi.Json.Codecs;
using ExtensionConfigUi.Model.Fields;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json.Codecs;

[TestFixture]
public class FieldCodecTests
{
    [Test]
    public void EveryFieldTypeOfTheModel_HasACodec()
    {
        Type[] fieldTypes = typeof(FieldNode)
            .Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(FieldNode)) && !type.IsAbstract)
            .ToArray();

        Assert.That(fieldTypes, Is.Not.Empty);
        Assert.That(FieldCodecs.ByFieldType.Keys, Is.EquivalentTo(fieldTypes));
    }

    [Test]
    public void OnlyTheBoolCodec_DoesNotAllowNull()
    {
        Type[] withoutNull = FieldCodecs
            .ByFieldType.Where(pair => !pair.Value.AllowsNull)
            .Select(pair => pair.Key)
            .ToArray();

        Assert.That(withoutNull, Is.EqualTo(new[] { typeof(BoolFieldNode) }));
    }
}
