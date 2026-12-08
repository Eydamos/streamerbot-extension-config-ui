using System;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Validation.Input.Rules;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>The names of the parts of a time and a duration, in the language of the user. They stand next to the input of each part.</summary>
internal sealed class UnitLabels
{
    public UnitLabels(UiText text)
    {
        Days = text.Get(ControlKeys.UnitDays);
        Hours = text.Get(ControlKeys.UnitHours);
        Minutes = text.Get(ControlKeys.UnitMinutes);
        Seconds = text.Get(ControlKeys.UnitSeconds);
    }

    public string Days { get; }

    public string Hours { get; }

    public string Minutes { get; }

    public string Seconds { get; }
}
