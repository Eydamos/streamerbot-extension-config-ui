using ExtensionConfigUi.Api.Builders.Support;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>The part of a field builder for fields with a default value, a minimum and a maximum.</summary>
/// <typeparam name="TSelf">The concrete builder, so the methods can be chained.</typeparam>
/// <typeparam name="T">The type of the value.</typeparam>
public abstract class RangeFieldBuilder<TSelf, T> : ValueFieldBuilder<TSelf>
    where TSelf : RangeFieldBuilder<TSelf, T>
    where T : struct
{
    private readonly SetOnce<T> _default;
    private readonly SetOnce<T> _min;
    private readonly SetOnce<T> _max;

    internal RangeFieldBuilder()
    {
        _default = Once<T>(nameof(Default));
        _min = Once<T>(nameof(Min));
        _max = Once<T>(nameof(Max));
    }

    /// <summary>Sets the default value.</summary>
    public TSelf Default(T value)
    {
        _default.Set(Normalize(value));
        return (TSelf)this;
    }

    /// <summary>Sets the smallest allowed value.</summary>
    public TSelf Min(T value)
    {
        _min.Set(Normalize(value));
        return (TSelf)this;
    }

    /// <summary>Sets the largest allowed value.</summary>
    public TSelf Max(T value)
    {
        _max.Set(Normalize(value));
        return (TSelf)this;
    }

    internal T? DefaultValue => _default.ValueOrNull();

    internal T? MinValue => _min.ValueOrNull();

    internal T? MaxValue => _max.ValueOrNull();

    /// <summary>Changes a value before it is stored, for example to drop the time of a date. The default keeps it.</summary>
    private protected virtual T Normalize(T value) => value;
}
