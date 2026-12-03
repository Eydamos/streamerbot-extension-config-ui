using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Support;

namespace ExtensionConfigUi.ViewModels.Structure;

/// <summary>
/// A page of the navigation. A page either holds fields and groups, or it is a folder that holds other pages. The
/// window shows the pages of a folder as an overview.
/// </summary>
internal sealed class PageViewModel : ContainerViewModel
{
    private bool _isSelected;
    private bool _isExpanded;

    public PageViewModel(PageNode node, UiText text, IReadOnlyList<NodeViewModel> children)
        : base(Guard.NotNull(node, nameof(node)).Key, text, children)
    {
        Title = node.Title.Resolve(text.Culture);
        Subtitle = node.Subtitle?.Resolve(text.Culture);
        IconName = node.Icon;
        Children = children;
        Pages = children.OfType<PageViewModel>().ToList();
        OpenCommand = new RelayCommand(() => IsSelected = true);
    }

    /// <summary>The page is the one that the window shows. The form keeps it the same as its selected page.</summary>
    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }

    /// <summary>The pages of this folder are shown in the navigation.</summary>
    public bool IsExpanded
    {
        get => _isExpanded;
        set => Set(ref _isExpanded, value);
    }

    /// <summary>Selects the page. The overview of a folder uses it for the cards of its pages.</summary>
    public ICommand OpenCommand { get; }

    public string Title { get; }

    /// <summary>The line under the title in the overview of a folder, or <c>null</c>.</summary>
    public string? Subtitle { get; }

    /// <summary>The name of the symbol, or <c>null</c>. The window finds the symbol, a name it does not know shows no symbol.</summary>
    public string? IconName { get; }

    public IReadOnlyList<NodeViewModel> Children { get; }

    /// <summary>The pages inside this page, for the navigation and the overview of a folder. Empty if it is no folder.</summary>
    public IReadOnlyList<PageViewModel> Pages { get; }

    /// <summary>True if the page holds other pages.</summary>
    public bool IsFolder => Pages.Count > 0;
}
