using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Containers;

/// <summary>A page of the navigation. A page holds pages (a folder) or fields and groups, the validator checks which.</summary>
internal sealed class PageNode : Node
{
    public PageNode(string key, LocalizedText title, LocalizedText? subtitle, string? icon, IEnumerable<Node> children)
        : base(key)
    {
        Title = Guard.NotNull(title, nameof(title));
        Subtitle = subtitle;
        Icon = icon;
        Children = ReadOnlyLists.Copy(children);
    }

    public LocalizedText Title { get; }

    public LocalizedText? Subtitle { get; }

    /// <summary>The name of a Wpf.Ui symbol. The model does not check it.</summary>
    public string? Icon { get; }

    public IReadOnlyList<Node> Children { get; }

    public override IEnumerable<Node> Contents => Children;
}
