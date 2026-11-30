using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a date and time field in local time, chosen to the minute. The kind of the values is ignored.</summary>
public sealed class DateTimeFieldBuilder : RangeFieldBuilder<DateTimeFieldBuilder, DateTime>
{
    internal DateTimeFieldBuilder() { }

    internal DateTimeFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new DateTimeFieldNode(key, LabelText(), HelpText(), Required, DefaultValue, MinValue, MaxValue);
    }
}
