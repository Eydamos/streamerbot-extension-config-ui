using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a decimal number field, optionally with a range and a step.</summary>
public sealed class DecimalFieldBuilder : NumberFieldBuilder<DecimalFieldBuilder, decimal>
{
    internal DecimalFieldBuilder() { }

    internal DecimalFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new DecimalFieldNode(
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
