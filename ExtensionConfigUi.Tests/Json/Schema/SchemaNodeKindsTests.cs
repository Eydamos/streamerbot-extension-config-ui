using System;
using System.Linq;
using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Json.Schema;

[TestFixture]
public class SchemaNodeKindsTests
{
    [Test]
    public void EveryConcreteNodeType_HasAKindWithAUniqueName()
    {
        Type[] nodeTypes = typeof(Node)
            .Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(Node)) && !type.IsAbstract)
            .ToArray();
        Type[] kindTypes = SchemaStructureKinds
            .All.Concat(SchemaFieldKinds.All)
            .Select(kind => kind.NodeType)
            .ToArray();

        Assert.That(kindTypes, Is.EquivalentTo(nodeTypes));
        Assert.That(SchemaStructureKinds.All.Concat(SchemaFieldKinds.All).Select(kind => kind.TypeName), Is.Unique);
    }

    [Test]
    public void ByName_UnknownName_IsNull()
    {
        Assert.That(SchemaNodeKinds.ByName("hologram"), Is.Null);
        Assert.That(SchemaNodeKinds.ByName("integer")!.NodeType, Is.EqualTo(typeof(IntegerFieldNode)));
    }
}
