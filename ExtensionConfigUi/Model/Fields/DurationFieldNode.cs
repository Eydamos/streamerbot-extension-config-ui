using System;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A length of time. With <see cref="AllowDays"/> the author also offers a days field.</summary>
internal sealed class DurationFieldNode : RangeFieldNode<TimeSpan>
{
    public DurationFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        TimeSpan? defaultValue,
        TimeSpan? min,
        TimeSpan? max,
        bool allowDays
    )
        : base(key, label, help, required, defaultValue, min, max)
    {
        AllowDays = allowDays;
    }

    public bool AllowDays { get; }
}
