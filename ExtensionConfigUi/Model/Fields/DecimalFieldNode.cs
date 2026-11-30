using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A decimal number, optionally with a range and a step. Uses <c>decimal</c> so steps such as 0.1 are exact.</summary>
internal sealed class DecimalFieldNode : NumberFieldNode<decimal>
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
        : base(key, label, help, required, defaultValue, min, max, step, noSlider) { }
}
