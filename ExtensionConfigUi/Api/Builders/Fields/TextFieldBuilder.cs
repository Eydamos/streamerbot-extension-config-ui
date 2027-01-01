using System;
using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes a text field, optionally with several lines.</summary>
public sealed class TextFieldBuilder : ValueFieldBuilder<TextFieldBuilder>
{
    private readonly SetOnce<string> _default;
    private readonly SetOnce<int> _multiline;

    internal TextFieldBuilder()
    {
        _default = Once<string>(nameof(Default));
        _multiline = Once<int>(nameof(Multiline));
    }

    /// <summary>Sets the default text. Spaces at the start and the end are removed.</summary>
    public TextFieldBuilder Default(string value)
    {
        _default.Set(Guard.NotNull(value, nameof(value)).Trim());
        return this;
    }

    /// <summary>Shows a text box with this many lines. With 1, the box has a single line and no line breaks.</summary>
    public TextFieldBuilder Multiline(int lines)
    {
        _multiline.Set(lines);
        return this;
    }

    internal TextFieldNode Build(string key, BuildContext context)
    {
        ReportRepeatedSetters(key, context);
        return new TextFieldNode(
            key,
            LabelText(),
            HelpText(),
            Required,
            _default.Value,
            _multiline.HasValue ? _multiline.Value : null
        );
    }
}
