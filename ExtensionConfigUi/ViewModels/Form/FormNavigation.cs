using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Structure;

namespace ExtensionConfigUi.ViewModels.Form;

/// <summary>
/// Knows where each field stands in the form: on which page and in which group. With this it shows a field (selects its
/// page, opens its group) and opens the folders of the selected page.
/// </summary>
internal sealed class FormNavigation
{
    private readonly Dictionary<FieldViewModel, (PageViewModel? Page, GroupViewModel? Group)> _places = new();

    // The folder of each page, or null for a page at the top.
    private readonly Dictionary<PageViewModel, PageViewModel?> _folders = new();

    private readonly IReadOnlyList<NodeViewModel> _roots;

    public FormNavigation(PageSelection selection, IReadOnlyList<NodeViewModel> roots)
    {
        Selection = Guard.NotNull(selection, nameof(selection));
        _roots = Guard.NotNull(roots, nameof(roots));
        foreach (NodeViewModel root in roots)
        {
            Index(root, null, null);
        }

        selection.Changed += OnSelectionChanged;
    }

    /// <summary>The selection that the pages share. A page that the user picks in the navigation is selected here.</summary>
    public PageSelection Selection { get; }

    /// <summary>Shows a field: selects its page and opens its group. A field that is not in the form changes nothing.</summary>
    public void Reveal(FieldViewModel field)
    {
        if (
            !_places.TryGetValue(
                Guard.NotNull(field, nameof(field)),
                out (PageViewModel? Page, GroupViewModel? Group) place
            )
        )
        {
            return;
        }

        if (place.Page is not null)
        {
            Selection.Select(place.Page);
        }

        if (place.Group is not null)
        {
            place.Group.IsExpanded = true;
        }
    }

    /// <summary>
    /// Chooses the page to start on: the page of <paramref name="target"/> if there is one, or else the first page that holds
    /// fields.
    /// </summary>
    public void SelectStartPage(FieldViewModel? target)
    {
        if (target is not null)
        {
            Reveal(target);
            return;
        }

        Selection.Select(FirstLeafPage(_roots));
    }

    private void Index(NodeViewModel node, PageViewModel? page, GroupViewModel? group)
    {
        switch (node)
        {
            case PageViewModel pageNode:
                _folders[pageNode] = page;
                foreach (NodeViewModel child in pageNode.Children)
                {
                    Index(child, pageNode, null);
                }

                break;
            case GroupViewModel groupNode:
                if (groupNode.Switch is not null)
                {
                    _places[groupNode.Switch] = (page, null);
                }

                foreach (FieldViewModel field in groupNode.Fields)
                {
                    _places[field] = (page, groupNode);
                }

                break;
            case FieldViewModel field:
                _places[field] = (page, group);
                break;
        }
    }

    private static PageViewModel? FirstLeafPage(IEnumerable<NodeViewModel> nodes)
    {
        foreach (PageViewModel page in nodes.OfType<PageViewModel>())
        {
            PageViewModel? leaf = page.IsFolder ? FirstLeafPage(page.Children) : page;
            if (leaf is not null)
            {
                return leaf;
            }
        }

        return null;
    }

    // The form, the navigation or a card of a folder selected a page. A selected folder is open too, so the navigation shows
    // its pages.
    private void OnSelectionChanged(object? sender, EventArgs e)
    {
        if (Selection.Selected is not { } page)
        {
            return;
        }

        if (page.IsFolder)
        {
            page.IsExpanded = true;
        }

        for (PageViewModel? folder = FolderOf(page); folder is not null; folder = FolderOf(folder))
        {
            folder.IsExpanded = true;
        }
    }

    private PageViewModel? FolderOf(PageViewModel page) =>
        _folders.TryGetValue(page, out PageViewModel? folder) ? folder : null;
}
