using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Model.Containers;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>The node kinds of the schema JSON. This is the one place that connects a node class with its name in the file.</summary>
internal static class SchemaNodeKinds
{
    private static readonly SchemaNodeKind[] _all = SchemaStructureKinds.All.Concat(SchemaFieldKinds.All).ToArray();

    private static readonly Dictionary<Type, SchemaNodeKind> _byType = _all.ToDictionary(kind => kind.NodeType);

    private static readonly Dictionary<string, SchemaNodeKind> _byName = _all.ToDictionary(
        kind => kind.TypeName,
        StringComparer.Ordinal
    );

    public static SchemaNodeKind For(Node node) =>
        _byType.TryGetValue(node.GetType(), out SchemaNodeKind? kind)
            ? kind
            : throw new InvalidOperationException("Unknown node type " + node.GetType().Name + ".");

    /// <summary>The kind with this <c>type</c> in the file, or <c>null</c> if there is none.</summary>
    public static SchemaNodeKind? ByName(string typeName) =>
        _byName.TryGetValue(typeName, out SchemaNodeKind? kind) ? kind : null;
}
