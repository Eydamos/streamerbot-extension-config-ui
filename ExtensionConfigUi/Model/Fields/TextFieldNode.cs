using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A text, optionally with several lines.</summary>
internal sealed class TextFieldNode : FieldNode
{
    public TextFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        string? defaultValue,
        int? multilineLines
    )
        : base(key, label, help, required)
    {
        Default = defaultValue;
        MultilineLines = multilineLines;
    }

    public string? Default { get; }

    /// <summary>The number of lines of a multiline text, or <c>null</c> for a single line.</summary>
    public int? MultilineLines { get; }
}
