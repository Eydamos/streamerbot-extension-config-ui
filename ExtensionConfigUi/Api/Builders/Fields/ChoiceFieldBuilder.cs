using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a field where one option out of a list is chosen.</summary>
public sealed class ChoiceFieldBuilder : ValueFieldBuilder<ChoiceFieldBuilder>
{
    private readonly List<ChoiceOption> _options = new();
    private readonly SetOnce<string> _default;

    internal ChoiceFieldBuilder()
    {
        _default = Once<string>(nameof(Default));
    }

    /// <summary>Adds an option with an English label.</summary>
    /// <param name="value">The value that is stored.</param>
    /// <param name="label">The English label that is shown.</param>
    public ChoiceFieldBuilder Option(string value, string label)
    {
        var option = new OptionBuilder();
        option.Label(label);
        _options.Add(new ChoiceOption(Guard.NotNull(value, nameof(value)), option.ToText()));
        return this;
    }

    /// <summary>Adds an option whose label has several languages.</summary>
    /// <param name="value">The value that is stored.</param>
    /// <param name="configure">Sets the label in one or more languages.</param>
    public ChoiceFieldBuilder Option(string value, Action<OptionBuilder> configure)
    {
        var option = new OptionBuilder();
        Guard.NotNull(configure, nameof(configure))(option);
        _options.Add(new ChoiceOption(Guard.NotNull(value, nameof(value)), option.ToText()));
        return this;
    }

    /// <summary>Sets the value of the option that is chosen at the start.</summary>
    public ChoiceFieldBuilder Default(string value)
    {
        _default.Set(Guard.NotNull(value, nameof(value)));
        return this;
    }

    internal ChoiceFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new ChoiceFieldNode(key, LabelText(), HelpText(), Required, _options, _default.Value);
    }
}
