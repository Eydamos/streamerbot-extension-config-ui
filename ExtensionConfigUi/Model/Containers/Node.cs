using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Model.Containers;

/// <summary>A node of the config tree: a page, a group or a field. Every node has a key.</summary>
internal abstract class Node
{
    protected Node(string key)
    {
        Key = Guard.NotNull(key, nameof(key));
    }

    public string Key { get; }

    /// <summary>The nodes directly inside this node in definition order. A group lists its switch first.</summary>
    public virtual IEnumerable<Node> Contents => Array.Empty<Node>();
}
