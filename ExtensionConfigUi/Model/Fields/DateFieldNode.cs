using System;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A date without a time.</summary>
internal sealed class DateFieldNode : RangeFieldNode<DateTime>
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
        : base(key, label, help, required, defaultValue, min, max) { }
}
