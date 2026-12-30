using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A day. The time of day does not count.</summary>
internal sealed class DateFieldViewModel : DatePickerFieldViewModel
{
    public DateFieldViewModel(DateFieldNode node, UiLocalizer localizer)
        : base(node, node.Min, node.Max, localizer) { }

    public override void Clear() => Date = null;

    protected override string InputSignature => DateSignature;

    protected override object? ReadValue() => Date;

    protected override void LoadInput(object? value) => Date = (DateTime?)value;
}
