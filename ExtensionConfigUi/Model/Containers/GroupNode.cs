using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Containers;

/// <summary>A group of fields that can be collapsed and can have an on/off switch.</summary>
internal sealed class GroupNode : Node
{
    public GroupNode(
        string key,
        LocalizedText title,
        LocalizedText? help,
        bool expanded,
        BoolFieldNode? groupSwitch,
        IEnumerable<FieldNode> children
    )
        : base(key)
    {
        Title = Guard.NotNull(title, nameof(title));
        Help = help;
        Expanded = expanded;
        Switch = groupSwitch;
        Children = ReadOnlyLists.Copy(children);
    }

    public LocalizedText Title { get; }

    public LocalizedText? Help { get; }

    public bool Expanded { get; }

    /// <summary>The switch in the group header, a required bool field, or <c>null</c> if the group has none.</summary>
    public BoolFieldNode? Switch { get; }

    public IReadOnlyList<FieldNode> Children { get; }

    public override IEnumerable<Node> Contents => Switch is null ? Children : Children.Prepend(Switch);
}
