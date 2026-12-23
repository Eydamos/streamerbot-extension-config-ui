using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>
/// A duration, typed as days (only with <c>AllowDays</c>), hours, minutes and seconds. Without days, the hours have no
/// limit, so 48 hours is a valid input. A stored duration keeps its exact value as long as the user changes no part.
/// </summary>
internal sealed class DurationFieldViewModel : FieldViewModel
{
    private readonly DurationFieldNode _node;

    public DurationFieldViewModel(DurationFieldNode node, UiLocalizer localizer)
        : base(node, localizer)
    {
        _node = node;
        Input = new DurationInput(node);
        Units = new UnitLabels(localizer, Input.MaxHours);
        Input.PropertyChanged += (_, _) => Refresh();
    }

    /// <summary>The names of the parts, for the labels next to the numbers.</summary>
    public UnitLabels Units { get; }

    public bool AllowDays => _node.AllowDays;

    /// <summary>The days, hours, minutes and seconds. The window binds to them.</summary>
    public DurationInput Input { get; }

    /// <summary>Empties the duration. Only an optional field has a button for it.</summary>
    public override void Clear() => Input.Clear();

    protected override string InputSignature => Input.Signature;

    protected override InputError? FindInputProblem() => Input.FindProblem(Key);

    protected override object? ReadValue() => Input.Value;

    protected override void LoadInput(object? value) => Input.Load((TimeSpan?)value);
}
