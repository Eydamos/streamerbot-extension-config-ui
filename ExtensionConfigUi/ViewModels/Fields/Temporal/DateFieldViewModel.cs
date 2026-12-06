using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A day. The time of day does not count.</summary>
internal sealed class DateFieldViewModel : FieldViewModel
{
    private DateTime? _date;

    public DateFieldViewModel(DateFieldNode node, UiLocalizer localizer)
        : base(node, localizer)
    {
        Min = node.Min?.Date;
        Max = node.Max?.Date;
    }

    /// <summary>The first day the calendar allows, or null without a minimum.</summary>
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

    /// <summary>The day as text for the closed field, in the language of the user, or a hint if no day is chosen.</summary>
    public string DateText => _date?.ToString("d", Localizer.Culture) ?? Localizer.Get(ControlKeys.PickDate);

    /// <summary>Empties the date. Only an optional field has a button for it.</summary>
    public override void Clear() => Date = null;

    protected override string InputSignature =>
        _date?.ToString("o", System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;

    protected override object? ReadValue() => _date;

    protected override void LoadInput(object? value) => Date = (DateTime?)value;
}
