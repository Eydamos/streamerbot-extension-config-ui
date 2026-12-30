using System;
using System.Globalization;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A field in which the user picks a day in a calendar. The time of day does not count here.</summary>
internal abstract class DatePickerFieldViewModel : FieldViewModel
{
    private DateTime? _date;

    protected DatePickerFieldViewModel(FieldNode node, DateTime? min, DateTime? max, UiLocalizer localizer)
        : base(node, localizer)
    {
        Min = min?.Date;
        Max = max?.Date;
    }

    public DateTime? Min { get; }

    public DateTime? Max { get; }

    public DateTime? Date
    {
        get => _date;
        set
        {
            if (SetInput(ref _date, value?.Date))
            {
                Raise(nameof(DateText));
            }
        }
    }

    /// <summary>The day in the format of the language of the user, or the invitation to pick one.</summary>
    public string DateText => _date?.ToString("d", Localizer.Culture) ?? Localizer.Get(ControlKeys.PickDate);

    /// <summary>The day as text. Two different days differ in it.</summary>
    protected string DateSignature => _date?.ToString("o", CultureInfo.InvariantCulture) ?? string.Empty;
}
