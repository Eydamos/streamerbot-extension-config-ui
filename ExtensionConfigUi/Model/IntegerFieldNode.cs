using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model;

/// <summary>A whole number, optionally with a range and a step.</summary>
internal sealed class IntegerFieldNode : FieldNode
{
    public IntegerFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        long? defaultValue,
        long? min,
        long? max,
        long? step,
        bool noSlider
    )
        : base(key, label, help, required)
    {
        Default = defaultValue;
        Min = min;
        Max = max;
        Step = step;
        NoSlider = noSlider;
    }

    public long? Default { get; }

    public long? Min { get; }

    public long? Max { get; }

    public long? Step { get; }

    public bool NoSlider { get; }
}
