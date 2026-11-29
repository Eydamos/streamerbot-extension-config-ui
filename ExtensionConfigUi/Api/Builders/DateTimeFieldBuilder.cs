using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

namespace ExtensionConfigUi.Api.Builders;

/// <summary>Describes a date and time field in local time, chosen to the minute. The kind of the values is ignored.</summary>
public sealed class DateTimeFieldBuilder : ValueFieldBuilder<DateTimeFieldBuilder>
{
    private readonly SetOnce<DateTime> _default;
    private readonly SetOnce<DateTime> _min;
    private readonly SetOnce<DateTime> _max;

    internal DateTimeFieldBuilder()
    {
        _default = Once<DateTime>("Default");
        _min = Once<DateTime>("Min");
        _max = Once<DateTime>("Max");
    }

    /// <summary>Sets the default value.</summary>
    public DateTimeFieldBuilder Default(DateTime value)
    {
        _default.Set(value);
        return this;
    }

    /// <summary>Sets the earliest allowed value.</summary>
    public DateTimeFieldBuilder Min(DateTime value)
    {
        _min.Set(value);
        return this;
    }

    /// <summary>Sets the latest allowed value.</summary>
    public DateTimeFieldBuilder Max(DateTime value)
    {
        _max.Set(value);
        return this;
    }

    internal DateTimeFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new DateTimeFieldNode(
            key,
            LabelText(),
            HelpText(),
            Required,
            _default.HasValue ? _default.Value : null,
            _min.HasValue ? _min.Value : null,
            _max.HasValue ? _max.Value : null
        );
    }
}
