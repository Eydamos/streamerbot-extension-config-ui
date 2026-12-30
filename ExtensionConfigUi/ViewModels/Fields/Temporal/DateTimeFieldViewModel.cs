using System;
using System.Globalization;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A day and a time of day. A time needs a day, without a time the day starts at 00:00.</summary>
internal sealed class DateTimeFieldViewModel : DatePickerFieldViewModel
{
    public DateTimeFieldViewModel(DateTimeFieldNode node, UiLocalizer localizer)
        : base(node, node.Min, node.Max, localizer)
    {
        Units = new UnitLabels(localizer);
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

    // Without this error, a time without a day would be an empty value, and saving would drop the time.
    protected override InputError? FindInputProblem() =>
        Time.FindProblem(Key)
        ?? (Date is null && !Time.IsEmpty ? new InputError(InputErrorCode.MissingDate, Key) : null);

    protected override object? ReadValue() => Date.HasValue ? Date.Value + (Time.Value ?? TimeSpan.Zero) : null;

    protected override void LoadInput(object? value)
    {
        var dateTime = (DateTime?)value;
        Time.Load(dateTime?.TimeOfDay);
        Date = dateTime;
    }
}
