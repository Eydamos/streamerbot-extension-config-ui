using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A time of day, typed as hours and minutes.</summary>
internal sealed class TimeFieldViewModel : FieldViewModel
{
    public TimeFieldViewModel(TimeFieldNode node, UiLocalizer localizer)
        : base(node, localizer)
    {
        Units = new UnitLabels(localizer, TimePartRules.MaxHoursOfTime);
        Time.PropertyChanged += (_, _) => Refresh();
    }

    /// <summary>The names of the parts, for the labels next to the numbers.</summary>
    public UnitLabels Units { get; }

    /// <summary>The hours and the minutes. The window binds to them.</summary>
    public TimeOfDayInput Time { get; } = new();

    /// <summary>Empties the time. Only an optional field has a button for it.</summary>
    public override void Clear() => Time.Clear();

    protected override string InputSignature => Time.Signature;

    protected override InputError? FindInputProblem() => Time.FindProblem(Key);

    protected override object? ReadValue() => Time.Value;

    protected override void LoadInput(object? value) => Time.Load((TimeSpan?)value);
}
