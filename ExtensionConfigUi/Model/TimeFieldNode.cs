using System;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model;

/// <summary>A time of day, to the minute.</summary>
internal sealed class TimeFieldNode : FieldNode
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
        : base(key, label, help, required)
    {
        Default = defaultValue;
        Min = min;
        Max = max;
    }

    public TimeSpan? Default { get; }

    public TimeSpan? Min { get; }

    public TimeSpan? Max { get; }
}
