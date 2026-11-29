using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model;

/// <summary>
/// The immutable description of a config: who owns it, its name, version and the tree of pages, groups and fields.
/// The constructor does not validate, the validator does. The lookup keeps the first node of a key that occurs twice.
/// </summary>
internal sealed class ConfigDescription
{
    private readonly IReadOnlyList<Node> _allNodes;
    private readonly IReadOnlyList<FieldNode> _fields;
    private readonly Dictionary<string, Node> _byKey = new(StringComparer.Ordinal);

    public ConfigDescription(
        string author,
        string name,
        LocalizedText? title,
        SemanticVersion version,
        SemanticVersion? requiredLibrary,
        IEnumerable<Node> root
    )
    {
        Author = Guard.NotNull(author, nameof(author));
        Name = Guard.NotNull(name, nameof(name));
        Title = title;
        Version = Guard.NotNull(version, nameof(version));
        RequiredLibrary = requiredLibrary;
        Root = ReadOnlyLists.Copy(root);

        var allNodes = new List<Node>();
        var fields = new List<FieldNode>();
        Collect(Root, allNodes, fields);
        _allNodes = ReadOnlyLists.Copy(allNodes);
        _fields = ReadOnlyLists.Copy(fields);
        foreach (Node node in allNodes)
        {
            if (!_byKey.ContainsKey(node.Key))
            {
                _byKey.Add(node.Key, node);
            }
        }
    }

    public string Author { get; }

    public string Name { get; }

    public LocalizedText? Title { get; }

    public SemanticVersion Version { get; }

    /// <summary>The library version the author requires, or <c>null</c> if none.</summary>
    public SemanticVersion? RequiredLibrary { get; }

    public IReadOnlyList<Node> Root { get; }

    /// <summary>Who owns the stored config: the author name and the config name, for example <c>anna.subathon</c>.</summary>
    public string OwnerId => Author + "." + Name;

    /// <summary>All fields in definition order. The switch of a group comes right before the fields of that group.</summary>
    public IReadOnlyList<FieldNode> Fields() => _fields;

    /// <summary>All nodes depth first in definition order: a page or group, then its children (a group: switch first).</summary>
    public IReadOnlyList<Node> AllNodes() => _allNodes;

    /// <summary>Finds a node by its key (page, group, field or group switch), or <c>null</c>.</summary>
    public Node? FindByKey(string key) =>
        _byKey.TryGetValue(Guard.NotNull(key, nameof(key)), out Node? node) ? node : null;

    private static void Collect(IEnumerable<Node> nodes, List<Node> allNodes, List<FieldNode> fields)
    {
        foreach (Node node in nodes)
        {
            allNodes.Add(node);
            switch (node)
            {
                case PageNode page:
                    Collect(page.Children, allNodes, fields);
                    break;
                case GroupNode group:
                    if (group.Switch is not null)
                    {
                        allNodes.Add(group.Switch);
                        fields.Add(group.Switch);
                    }

                    foreach (FieldNode child in group.Children)
                    {
                        allNodes.Add(child);
                        fields.Add(child);
                    }

                    break;
                case FieldNode field:
                    fields.Add(field);
                    break;
            }
        }
    }
}
