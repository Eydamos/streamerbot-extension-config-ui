using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A day. The time of day does not count.</summary>
internal sealed class DateFieldViewModel : FieldViewModel
{
    private DateTime? _date;

    public DateFieldViewModel(DateFieldNode node, UiLocalizer localizer)
        : base(node, localizer) { }

    public DateTime? Date
    {
        get => _date;
        set
        {
            if (Set(ref _date, value?.Date))
            {
                Refresh();
            }
        }
    }

    /// <summary>Empties the date. Only an optional field has a button for it.</summary>
    public override void Clear() => Date = null;

    protected override string InputSignature =>
        _date?.ToString("o", System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;

    protected override object? ReadValue() => _date;

    protected override void LoadInput(object? value) => Date = (DateTime?)value;
}
