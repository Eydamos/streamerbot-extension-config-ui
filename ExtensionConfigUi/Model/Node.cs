using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Model;

/// <summary>A node of the config tree: a page, a group or a field. Every node has a key.</summary>
internal abstract class Node
{
    protected Node(string key)
    {
        Key = Guard.NotNull(key, nameof(key));
    }

    public string Key { get; }
}
