using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

namespace ExtensionConfigUi.Api.Builders;

/// <summary>Describes a whole number field, optionally with a range and a step.</summary>
public sealed class IntegerFieldBuilder : ValueFieldBuilder<IntegerFieldBuilder>
{
    private readonly SetOnce<long> _default;
    private readonly SetOnce<long> _min;
    private readonly SetOnce<long> _max;
    private readonly SetOnce<long> _step;
    private readonly SetOnce<bool> _noSlider;

    internal IntegerFieldBuilder()
    {
        _default = Once<long>("Default");
        _min = Once<long>("Min");
        _max = Once<long>("Max");
        _step = Once<long>("Step");
        _noSlider = Once<bool>("NoSlider");
    }

    /// <summary>Sets the default value.</summary>
    public IntegerFieldBuilder Default(long value)
    {
        _default.Set(value);
        return this;
    }

    /// <summary>Sets the smallest allowed value.</summary>
    public IntegerFieldBuilder Min(long value)
    {
        _min.Set(value);
        return this;
    }

    /// <summary>Sets the largest allowed value.</summary>
    public IntegerFieldBuilder Max(long value)
    {
        _max.Set(value);
        return this;
    }

    /// <summary>Sets the step between allowed values.</summary>
    public IntegerFieldBuilder Step(long value)
    {
        _step.Set(value);
        return this;
    }

    /// <summary>Shows no slider, even when a minimum and a maximum are set.</summary>
    public IntegerFieldBuilder NoSlider()
    {
        _noSlider.Set(true);
        return this;
    }

    internal IntegerFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new IntegerFieldNode(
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
