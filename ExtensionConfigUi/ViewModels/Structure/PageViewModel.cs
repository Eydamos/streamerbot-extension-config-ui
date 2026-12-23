using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.ViewModels.Structure;

/// <summary>
/// A page of the navigation. A page either holds fields and groups, or it is a folder that holds other pages. The
/// window shows the pages of a folder as an overview.
/// </summary>
internal sealed class PageViewModel : ContainerViewModel
{
    public PageViewModel(PageNode node, UiLocalizer localizer, IReadOnlyList<NodeViewModel> children)
        : base(Guard.NotNull(node, nameof(node)).Key, children)
    {
        Title = node.Title.Resolve(localizer.Culture);
        Subtitle = node.Subtitle?.Resolve(localizer.Culture);
        IconName = node.Icon;
        Children = children;
    }

    public string Title { get; }

    /// <summary>The line under the title in the overview of a folder, or <c>null</c>.</summary>
    public string? Subtitle { get; }

    /// <summary>The name of the symbol, or <c>null</c>. The window finds the symbol, a name it does not know shows no symbol.</summary>
    public string? IconName { get; }

    public IReadOnlyList<NodeViewModel> Children { get; }

    /// <summary>True if the page holds other pages.</summary>
    public bool IsFolder => Children.OfType<PageViewModel>().Any();
}
