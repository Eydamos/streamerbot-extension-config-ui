using System;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A time of day, to the minute.</summary>
internal sealed class TimeFieldNode : RangeFieldNode<TimeSpan>
{
    public TimeFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        TimeSpan? defaultValue,
        TimeSpan? min,
        TimeSpan? max
    )
        : base(key, label, help, required, defaultValue, min, max) { }
}
