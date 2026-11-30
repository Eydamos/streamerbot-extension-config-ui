using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a date field. A time of day in the values is dropped.</summary>
public sealed class DateFieldBuilder : RangeFieldBuilder<DateFieldBuilder, DateTime>
{
    internal DateFieldBuilder() { }

    private protected override DateTime Normalize(DateTime value) => value.Date;

    internal DateFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new DateFieldNode(key, LabelText(), HelpText(), Required, DefaultValue, MinValue, MaxValue);
    }
}
