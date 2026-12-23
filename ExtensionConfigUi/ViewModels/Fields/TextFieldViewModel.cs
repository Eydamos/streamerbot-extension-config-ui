using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.ViewModels.Fields;

/// <summary>A text. The value is the text without spaces at the start and the end, a text of only spaces is empty.</summary>
internal sealed class TextFieldViewModel : FieldViewModel
{
    private string _value = string.Empty;

    public TextFieldViewModel(TextFieldNode node, UiLocalizer localizer)
        : base(node, localizer)
    {
        MultilineLines = node.MultilineLines;
    }

    /// <summary>The number of lines of a multiline text, or <c>null</c> for a text of one line.</summary>
    public int? MultilineLines { get; }

    public string Value
    {
        get => _value;
        set
        {
            if (Set(ref _value, value ?? string.Empty))
            {
                Refresh();
            }
        }
    }

    protected override string InputSignature => _value;

    protected override object? ReadValue()
    {
        string trimmed = _value.Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }

    protected override void LoadInput(object? value) => Value = (string?)value ?? string.Empty;
}
