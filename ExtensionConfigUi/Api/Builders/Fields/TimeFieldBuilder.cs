using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a time of day field, chosen to the minute.</summary>
public sealed class TimeFieldBuilder : RangeFieldBuilder<TimeFieldBuilder, TimeSpan>
{
    internal TimeFieldBuilder() { }

    internal TimeFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new TimeFieldNode(key, LabelText(), HelpText(), Required, DefaultValue, MinValue, MaxValue);
    }
}
