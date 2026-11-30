using System;
using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a field for a length of time. The author can also offer a days field.</summary>
public sealed class DurationFieldBuilder : RangeFieldBuilder<DurationFieldBuilder, TimeSpan>
{
    private readonly SetOnce<bool> _allowDays;

    internal DurationFieldBuilder()
    {
        _allowDays = Once<bool>(nameof(AllowDays));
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
            DefaultValue,
            MinValue,
            MaxValue,
            _allowDays.HasValue
        );
    }
}
