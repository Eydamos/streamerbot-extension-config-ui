using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Fields;

namespace ExtensionConfigUi.ViewModels.Structure;

/// <summary>
/// A group of fields that can be opened and closed. A group can have a switch in its head. While the switch is off, the
/// fields of the group are inactive: they are shown grayed out, not checked, and keep their values.
/// </summary>
internal sealed class GroupViewModel : ContainerViewModel
{
    private bool _isExpanded;

    public GroupViewModel(
        GroupNode node,
        UiLocalizer localizer,
        BoolFieldViewModel? groupSwitch,
        IReadOnlyList<FieldViewModel> fields
    )
        : base(Guard.NotNull(node, nameof(node)).Key, localizer, MarkSourcesOf(groupSwitch, fields))
    {
        Title = node.Title.Resolve(localizer.Culture);
        Help = node.Help?.Resolve(localizer.Culture);
        _isExpanded = node.Expanded;
        Switch = groupSwitch;
        Fields = Guard.NotNull(fields, nameof(fields));
        if (groupSwitch is not null)
        {
            groupSwitch.PropertyChanged += OnSwitchChanged;
        }

        UpdateActivity();
    }

    public string Title { get; }

    public string? Help { get; }

    /// <summary>The switch in the head of the group, or <c>null</c> if the group has none.</summary>
    public BoolFieldViewModel? Switch { get; }

    public IReadOnlyList<FieldViewModel> Fields { get; }

    public bool IsExpanded
    {
        get => _isExpanded;
        set => Set(ref _isExpanded, value);
    }

    // Turns the fields on or off to match the switch. The values of the fields are loaded before the group is made.
    private void UpdateActivity()
    {
        bool isActive = Switch?.Value ?? true;
        foreach (FieldViewModel field in Fields)
        {
            field.IsActive = isActive;
        }
    }

    private static List<NodeViewModel> MarkSourcesOf(
        BoolFieldViewModel? groupSwitch,
        IReadOnlyList<FieldViewModel> fields
    ) => (groupSwitch is null ? fields : fields.Prepend(groupSwitch)).Cast<NodeViewModel>().ToList();

    private void OnSwitchChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(BoolFieldViewModel.Value))
        {
            UpdateActivity();
        }
    }
}
