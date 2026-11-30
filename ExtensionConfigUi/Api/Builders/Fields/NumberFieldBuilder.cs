using ExtensionConfigUi.Api.Builders.Support;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>The part of a field builder for numbers: a range, a step and an optional slider.</summary>
/// <typeparam name="TSelf">The concrete builder, so the methods can be chained.</typeparam>
/// <typeparam name="T">The type of the number.</typeparam>
public abstract class NumberFieldBuilder<TSelf, T> : RangeFieldBuilder<TSelf, T>
    where TSelf : NumberFieldBuilder<TSelf, T>
    where T : struct
{
    private readonly SetOnce<T> _step;
    private readonly SetOnce<bool> _noSlider;

    internal NumberFieldBuilder()
    {
        _step = Once<T>(nameof(Step));
        _noSlider = Once<bool>(nameof(NoSlider));
    }

    /// <summary>Sets the step between allowed values.</summary>
    public TSelf Step(T value)
    {
        _step.Set(value);
        return (TSelf)this;
    }

    /// <summary>Shows no slider, even when a minimum and a maximum are set.</summary>
    public TSelf NoSlider()
    {
        _noSlider.Set(true);
        return (TSelf)this;
    }

    internal T? StepValue => _step.ValueOrNull();

    internal bool NoSliderSet => _noSlider.HasValue;
}
