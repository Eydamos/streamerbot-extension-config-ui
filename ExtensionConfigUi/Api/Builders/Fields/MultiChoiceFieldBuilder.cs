using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a field where several options out of a list are chosen.</summary>
public sealed class MultiChoiceFieldBuilder : ValueFieldBuilder<MultiChoiceFieldBuilder>
{
    private readonly List<ChoiceOption> _options = new();
    private readonly SetOnce<string[]> _default;
    private readonly SetOnce<int> _minSelected;
    private readonly SetOnce<int> _maxSelected;
    private readonly SetOnce<bool> _asList;

    internal MultiChoiceFieldBuilder()
    {
        _default = Once<string[]>(nameof(Default));
        _minSelected = Once<int>(nameof(MinSelected));
        _maxSelected = Once<int>(nameof(MaxSelected));
        _asList = Once<bool>(nameof(AsList));
    }

    /// <summary>Adds an option with an English label.</summary>
    /// <param name="value">The value that is stored.</param>
    /// <param name="label">The English label that is shown.</param>
    public MultiChoiceFieldBuilder Option(string value, string label)
    {
        var option = new OptionBuilder();
        option.Label(label);
        _options.Add(new ChoiceOption(Guard.NotNull(value, nameof(value)), option.ToText()));
        return this;
    }

    /// <summary>Adds an option whose label has several languages.</summary>
    /// <param name="value">The value that is stored.</param>
    /// <param name="configure">Sets the label in one or more languages.</param>
    public MultiChoiceFieldBuilder Option(string value, Action<OptionBuilder> configure)
    {
        var option = new OptionBuilder();
        Guard.NotNull(configure, nameof(configure))(option);
        _options.Add(new ChoiceOption(Guard.NotNull(value, nameof(value)), option.ToText()));
        return this;
    }

    /// <summary>Sets the values of the options that are chosen at the start. Without a value nothing is chosen.</summary>
    public MultiChoiceFieldBuilder Default(params string[] values)
    {
        foreach (string value in Guard.NotNull(values, nameof(values)))
        {
            Guard.NotNull(value, nameof(values));
        }

        _default.Set((string[])values.Clone());
        return this;
    }

    /// <summary>Requires at least this many chosen options.</summary>
    public MultiChoiceFieldBuilder MinSelected(int count)
    {
        _minSelected.Set(count);
        return this;
    }

    /// <summary>Allows at most this many chosen options.</summary>
    public MultiChoiceFieldBuilder MaxSelected(int count)
    {
        _maxSelected.Set(count);
        return this;
    }

    /// <summary>Shows all options in a list instead of a drop-down.</summary>
    public MultiChoiceFieldBuilder AsList()
    {
        _asList.Set(true);
        return this;
    }

    internal MultiChoiceFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new MultiChoiceFieldNode(
            key,
            LabelText(),
            HelpText(),
            Required,
            _options,
            _default.Value,
            _minSelected.HasValue ? _minSelected.Value : null,
            _maxSelected.HasValue ? _maxSelected.Value : null,
            _asList.HasValue
        );
    }
}
