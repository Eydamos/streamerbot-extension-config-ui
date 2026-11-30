using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A number with a range and a step. The slider can be switched off.</summary>
/// <typeparam name="T">The type of the number.</typeparam>
internal abstract class NumberFieldNode<T> : RangeFieldNode<T>
    where T : struct
{
    protected NumberFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        T? defaultValue,
        T? min,
        T? max,
        T? step,
        bool noSlider
    )
        : base(key, label, help, required, defaultValue, min, max)
    {
        Step = step;
        NoSlider = noSlider;
    }

    public T? Step { get; }

    public bool NoSlider { get; }
}
