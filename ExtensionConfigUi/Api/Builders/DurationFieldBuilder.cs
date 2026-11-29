using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model;

namespace ExtensionConfigUi.Api.Builders;

/// <summary>Describes a field for a length of time. The author can also offer a days field.</summary>
public sealed class DurationFieldBuilder : ValueFieldBuilder<DurationFieldBuilder>
{
    private readonly SetOnce<TimeSpan> _default;
    private readonly SetOnce<TimeSpan> _min;
    private readonly SetOnce<TimeSpan> _max;
    private readonly SetOnce<bool> _allowDays;

    internal DurationFieldBuilder()
    {
        _default = Once<TimeSpan>("Default");
        _min = Once<TimeSpan>("Min");
        _max = Once<TimeSpan>("Max");
        _allowDays = Once<bool>("AllowDays");
    }

    /// <summary>Sets the default value.</summary>
    public DurationFieldBuilder Default(TimeSpan value)
    {
        _default.Set(value);
        return this;
    }

    /// <summary>Sets the earliest allowed value.</summary>
    public DurationFieldBuilder Min(TimeSpan value)
    {
        _min.Set(value);
        return this;
    }

    /// <summary>Sets the latest allowed value.</summary>
    public DurationFieldBuilder Max(TimeSpan value)
    {
        _max.Set(value);
        return this;
    }

    /// <summary>Adds a days field. Without it hours are not limited to 23.</summary>
    public DurationFieldBuilder AllowDays()
    {
        _allowDays.Set(true);
        return this;
    }

    internal DurationFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new DurationFieldNode(
            key,
            LabelText(),
            HelpText(),
            Required,
            _default.HasValue ? _default.Value : null,
            _min.HasValue ? _min.Value : null,
            _max.HasValue ? _max.Value : null,
            _allowDays.HasValue
        );
    }
}
