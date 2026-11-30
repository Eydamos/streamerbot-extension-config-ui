using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a yes/no field. It is always required and is false unless a default is set.</summary>
public sealed class BoolFieldBuilder : FieldBuilder<BoolFieldBuilder>
{
    private readonly SetOnce<bool> _default;
    private readonly SetOnce<bool> _asCheckbox;

    internal BoolFieldBuilder()
    {
        _default = Once<bool>(nameof(Default));
        _asCheckbox = Once<bool>(nameof(AsCheckbox));
    }

    /// <summary>Sets the default. Without it the field is false.</summary>
    public BoolFieldBuilder Default(bool value)
    {
        _default.Set(value);
        return this;
    }

    /// <summary>Shows a checkbox instead of a toggle.</summary>
    public BoolFieldBuilder AsCheckbox()
    {
        _asCheckbox.Set(true);
        return this;
    }

    internal BoolFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new BoolFieldNode(
            key,
            LabelText(),
            HelpText(),
            _default.HasValue && _default.Value,
            _asCheckbox.HasValue
        );
    }
}
