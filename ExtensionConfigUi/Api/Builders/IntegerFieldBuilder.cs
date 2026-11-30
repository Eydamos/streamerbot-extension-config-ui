using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

namespace ExtensionConfigUi.Api.Builders;

/// <summary>Describes a whole number field, optionally with a range and a step.</summary>
public sealed class IntegerFieldBuilder : NumberFieldBuilder<IntegerFieldBuilder, long>
{
    internal IntegerFieldBuilder() { }

    internal IntegerFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new IntegerFieldNode(
            key,
            LabelText(),
            HelpText(),
            Required,
            DefaultValue,
            MinValue,
            MaxValue,
            StepValue,
            NoSliderSet
        );
    }
}
