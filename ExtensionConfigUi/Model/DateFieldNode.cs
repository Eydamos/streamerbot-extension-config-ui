using System;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model;

/// <summary>A date without a time.</summary>
internal sealed class DateFieldNode : FieldNode
{
    public DateFieldNode(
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
