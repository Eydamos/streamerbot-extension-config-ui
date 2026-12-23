using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>A time of day, typed as hours and minutes.</summary>
internal sealed class TimeFieldViewModel : TimePartsFieldViewModel<TimeOfDayInput>
{
    public TimeFieldViewModel(TimeFieldNode node, UiLocalizer localizer)
        : base(node, localizer, new TimeOfDayInput()) { }

    public TimeOfDayInput Time => Parts;
}
