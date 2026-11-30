using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A whole number, optionally with a range and a step.</summary>
internal sealed class IntegerFieldNode : NumberFieldNode<long>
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
        : base(key, label, help, required, defaultValue, min, max, step, noSlider) { }
}
