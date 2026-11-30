using ExtensionConfigUi.Api.Builders.Support;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>The part of a field builder for fields that can be optional. A field is required unless it says otherwise.</summary>
/// <typeparam name="TSelf">The concrete builder, so the methods can be chained.</typeparam>
public abstract class ValueFieldBuilder<TSelf> : FieldBuilder<TSelf>
    where TSelf : ValueFieldBuilder<TSelf>
{
    private readonly SetOnce<bool> _optional;

    internal ValueFieldBuilder()
    {
        _optional = Once<bool>(nameof(Optional));
    }

    /// <summary>Allows the field to stay empty. Without this call the field is required.</summary>
    public TSelf Optional()
    {
        _optional.Set(true);
        return (TSelf)this;
    }

    internal bool Required => !_optional.HasValue;
}
