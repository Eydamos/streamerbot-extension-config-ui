using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

namespace ExtensionConfigUi.Api.Builders;

/// <summary>Describes a date field. A time of day in the values is dropped.</summary>
public sealed class DateFieldBuilder : ValueFieldBuilder<DateFieldBuilder>
{
    private readonly SetOnce<DateTime> _default;
    private readonly SetOnce<DateTime> _min;
    private readonly SetOnce<DateTime> _max;

    internal DateFieldBuilder()
    {
        _default = Once<DateTime>("Default");
        _min = Once<DateTime>("Min");
        _max = Once<DateTime>("Max");
    }

    /// <summary>Sets the default value.</summary>
    public DateFieldBuilder Default(DateTime value)
    {
        _default.Set(value.Date);
        return this;
    }

    /// <summary>Sets the earliest allowed value.</summary>
    public DateFieldBuilder Min(DateTime value)
    {
        _min.Set(value.Date);
        return this;
    }

    /// <summary>Sets the latest allowed value.</summary>
    public DateFieldBuilder Max(DateTime value)
    {
        _max.Set(value.Date);
        return this;
    }

    internal DateFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new DateFieldNode(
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
