using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model;

/// <summary>A decimal number, optionally with a range and a step. Uses <c>decimal</c> so steps such as 0.1 are exact.</summary>
internal sealed class DecimalFieldNode : FieldNode
{
    public DecimalFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        decimal? defaultValue,
        decimal? min,
        decimal? max,
        decimal? step,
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

    public decimal? Default { get; }

    public decimal? Min { get; }

    public decimal? Max { get; }

    public decimal? Step { get; }

    public bool NoSlider { get; }
}
