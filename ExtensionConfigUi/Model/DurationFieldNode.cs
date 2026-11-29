using System;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model;

/// <summary>A length of time. With <see cref="AllowDays"/> the author also offers a days field.</summary>
internal sealed class DurationFieldNode : FieldNode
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
        : base(key, label, help, required)
    {
        Default = defaultValue;
        Min = min;
        Max = max;
        AllowDays = allowDays;
    }

    public TimeSpan? Default { get; }

    public TimeSpan? Min { get; }

    public TimeSpan? Max { get; }

    public bool AllowDays { get; }
}
