using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.ViewModels.Structure;

/// <summary>A page or a group. Its three marks come from the nodes inside it and change when one of them changes.</summary>
internal abstract class ContainerViewModel : NodeViewModel
{
    // The nodes that the marks of this container come from.
    private readonly IReadOnlyList<NodeViewModel> _markSources;
    private bool _isExpanded;

    protected ContainerViewModel(string key, UiLocalizer localizer, IReadOnlyList<NodeViewModel> markSources)
        : base(key, localizer)
    {
        _markSources = Guard.NotNull(markSources, nameof(markSources));
        foreach (NodeViewModel source in markSources)
        {
            source.PropertyChanged += OnSourceChanged;
        }

        UpdateMarks();
    }

    /// <summary>The node shows its content: a group is open, a folder shows its pages in the navigation.</summary>
    public bool IsExpanded
    {
        get => _isExpanded;
        set => Set(ref _isExpanded, value);
    }

    private void OnSourceChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(HasError) or nameof(HasNew) or nameof(HasChanged))
        {
            UpdateMarks();
        }
    }

    private void UpdateMarks()
    {
        HasError = _markSources.Any(source => source.HasError);
        HasNew = _markSources.Any(source => source.HasNew);
        HasChanged = _markSources.Any(source => source.HasChanged);
    }
}
