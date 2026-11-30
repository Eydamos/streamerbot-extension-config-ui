using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Api.Builders.Fields;

/// <summary>Describes one option of a choice, with its label in one or more languages.</summary>
public sealed class OptionBuilder
{
    private readonly TextRecorder _label = new();

    internal OptionBuilder() { }

    /// <summary>Sets the English label.</summary>
    public OptionBuilder Label(string text)
    {
        _label.Add(null, text);
        return this;
    }

    /// <summary>Sets the label for a language such as <c>de</c> or <c>de-CH</c>.</summary>
    public OptionBuilder Label(string culture, string text)
    {
        _label.Add(Guard.NotNull(culture, nameof(culture)), text);
        return this;
    }

    internal LocalizedText ToText() => _label.ToText();
}
