using System;
using System.Globalization;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A day and a time of day. Without a day the field is empty, without a time the day starts at 00:00.</summary>
internal sealed class DateTimeFieldViewModel : DatePickerFieldViewModel
{
    public DateTimeFieldViewModel(DateTimeFieldNode node, UiText text)
        : base(node, node.Min, node.Max, text)
    {
        Units = new UnitLabels(text);
        Time.PropertyChanged += (_, _) => Refresh();
    }

    public UnitLabels Units { get; }

    public TimeOfDayInput Time { get; } = new();

    public override void Clear()
    {
        Time.Clear();
        Date = null;
    }

    protected override string InputSignature => DateSignature + "|" + Time.Signature;

    protected override InputError? FindInputProblem() => Time.FindProblem(Key);

    protected override object? ReadValue() => Date.HasValue ? Date.Value + (Time.Value ?? TimeSpan.Zero) : null;

    protected override void LoadInput(object? value)
    {
        var dateTime = (DateTime?)value;
        Time.Load(dateTime?.TimeOfDay);
        Date = dateTime;
    }
}
