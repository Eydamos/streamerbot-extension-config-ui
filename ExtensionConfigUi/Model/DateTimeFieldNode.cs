using System;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model;

/// <summary>A date and a time of day in local time, without a time zone.</summary>
internal sealed class DateTimeFieldNode : FieldNode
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
        : base(key, label, help, required)
    {
        Default = defaultValue;
        Min = min;
        Max = max;
    }

    public DateTime? Default { get; }

    public DateTime? Min { get; }

    public DateTime? Max { get; }
}
