using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

namespace ExtensionConfigUi.Api.Builders;

/// <summary>Describes a time of day field, chosen to the minute.</summary>
public sealed class TimeFieldBuilder : ValueFieldBuilder<TimeFieldBuilder>
{
    private readonly SetOnce<TimeSpan> _default;
    private readonly SetOnce<TimeSpan> _min;
    private readonly SetOnce<TimeSpan> _max;

    internal TimeFieldBuilder()
    {
        _default = Once<TimeSpan>("Default");
        _min = Once<TimeSpan>("Min");
        _max = Once<TimeSpan>("Max");
    }

    /// <summary>Sets the default value.</summary>
    public TimeFieldBuilder Default(TimeSpan value)
    {
        _default.Set(value);
        return this;
    }

    /// <summary>Sets the earliest allowed value.</summary>
    public TimeFieldBuilder Min(TimeSpan value)
    {
        _min.Set(value);
        return this;
    }

    /// <summary>Sets the latest allowed value.</summary>
    public TimeFieldBuilder Max(TimeSpan value)
    {
        _max.Set(value);
        return this;
    }

    internal TimeFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new TimeFieldNode(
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
