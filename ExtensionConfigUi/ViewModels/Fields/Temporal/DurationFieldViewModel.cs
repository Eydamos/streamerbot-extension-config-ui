using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>
/// A duration, typed as days (only with <c>AllowDays</c>), hours, minutes and seconds. Without days, the hours have no
/// limit, so 48 hours is a valid input. A stored duration keeps its exact value as long as the user changes no part.
/// </summary>
internal sealed class DurationFieldViewModel : TimePartsFieldViewModel<DurationInput>
{
    private readonly DurationFieldNode _node;

    public DurationFieldViewModel(DurationFieldNode node, UiLocalizer localizer)
        : base(node, localizer, new DurationInput(node))
    {
        _node = node;
    }

    public bool AllowDays => _node.AllowDays;

    public DurationInput Input => Parts;
}
