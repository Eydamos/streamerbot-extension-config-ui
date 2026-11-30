using System;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A date and a time of day in local time, without a time zone.</summary>
internal sealed class DateTimeFieldNode : RangeFieldNode<DateTime>
{
    public DateTimeFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        DateTime? defaultValue,
        DateTime? min,
        DateTime? max
    )
        : base(key, label, help, required, defaultValue, min, max) { }
}
