using System;
using System.Globalization;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A day and a time of day. A time needs a day, without a time the day starts at 00:00.</summary>
internal sealed class DateTimeFieldViewModel : FieldViewModel
{
    private DateTime? _date;

    public DateTimeFieldViewModel(DateTimeFieldNode node, UiLocalizer localizer)
        : base(node, localizer)
    {
        Units = new UnitLabels(localizer, TimePartRules.MaxHoursOfTime);
        Time.PropertyChanged += (_, _) => Refresh();
        Min = node.Min?.Date;
        Max = node.Max?.Date;
    }

    /// <summary>The first day the calendar allows, or null without a minimum. The time of the minimum is only checked on save.</summary>
    public DateTime? Min { get; }

    /// <summary>The last day the calendar allows, or null without a maximum.</summary>
    public DateTime? Max { get; }

    public DateTime? Date
    {
        get => _date;
        set
        {
            if (Set(ref _date, value?.Date))
            {
                Raise(nameof(DateText));
                Refresh();
            }
        }
    }

    /// <summary>The names of the parts, for the labels next to the numbers.</summary>
    public UnitLabels Units { get; }

    /// <summary>The hours and the minutes. The window binds to them.</summary>
    public TimeOfDayInput Time { get; } = new();

    /// <summary>The day as text for the closed field, in the language of the user, or a hint if no day is chosen.</summary>
    public string DateText => _date?.ToString("d", Localizer.Culture) ?? Localizer.Get(ControlKeys.PickDate);

    /// <summary>Empties the day and the time. Only an optional field has a button for it.</summary>
    public override void Clear()
    {
        Time.Clear();
        Date = null;
    }

    protected override string InputSignature =>
        (_date?.ToString("o", CultureInfo.InvariantCulture) ?? string.Empty) + "|" + Time.Signature;

    // Without this error, a time without a day would be an empty value, and saving would drop the time.
    protected override InputError? FindInputProblem() =>
        Time.FindProblem(Key)
        ?? (_date is null && !Time.IsEmpty ? new InputError(InputErrorCode.MissingDate, Key) : null);

    protected override object? ReadValue() => _date.HasValue ? _date.Value + (Time.Value ?? TimeSpan.Zero) : null;

    protected override void LoadInput(object? value)
    {
        var dateTime = (DateTime?)value;
        Time.Load(dateTime?.TimeOfDay);
        Date = dateTime;
    }
}
