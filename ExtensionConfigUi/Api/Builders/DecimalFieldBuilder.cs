using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

namespace ExtensionConfigUi.Api.Builders;

/// <summary>Describes a decimal number field, optionally with a range and a step.</summary>
public sealed class DecimalFieldBuilder : ValueFieldBuilder<DecimalFieldBuilder>
{
    private readonly SetOnce<decimal> _default;
    private readonly SetOnce<decimal> _min;
    private readonly SetOnce<decimal> _max;
    private readonly SetOnce<decimal> _step;
    private readonly SetOnce<bool> _noSlider;

    internal DecimalFieldBuilder()
    {
        _default = Once<decimal>("Default");
        _min = Once<decimal>("Min");
        _max = Once<decimal>("Max");
        _step = Once<decimal>("Step");
        _noSlider = Once<bool>("NoSlider");
    }

    /// <summary>Sets the default value.</summary>
    public DecimalFieldBuilder Default(decimal value)
    {
        _default.Set(value);
        return this;
    }

    /// <summary>Sets the smallest allowed value.</summary>
    public DecimalFieldBuilder Min(decimal value)
    {
        _min.Set(value);
        return this;
    }

    /// <summary>Sets the largest allowed value.</summary>
    public DecimalFieldBuilder Max(decimal value)
    {
        _max.Set(value);
        return this;
    }

    /// <summary>Sets the step between allowed values.</summary>
    public DecimalFieldBuilder Step(decimal value)
    {
        _step.Set(value);
        return this;
    }

    /// <summary>Shows no slider, even when a minimum and a maximum are set.</summary>
    public DecimalFieldBuilder NoSlider()
    {
        _noSlider.Set(true);
        return this;
    }

    internal DecimalFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new DecimalFieldNode(
            key,
            LabelText(),
            HelpText(),
            Required,
            _default.HasValue ? _default.Value : null,
            _min.HasValue ? _min.Value : null,
            _max.HasValue ? _max.Value : null,
            _step.HasValue ? _step.Value : null,
            _noSlider.HasValue
        );
    }
}
