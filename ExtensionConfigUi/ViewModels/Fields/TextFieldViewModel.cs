using System;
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

    public bool IsMultiline => MultilineLines.HasValue;

    /// <summary>The height of the box in lines: the lines of the author, or 1 for a text of one line.</summary>
    public int MinLines => MultilineLines ?? 1;

    /// <summary>The box grows with the text up to this number of lines, then it scrolls: twice the lines, but at least 10.</summary>
    public int MaxLines => MultilineLines.HasValue ? Math.Max(2 * MultilineLines.Value, 10) : 1;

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

    /// <summary>Empties an optional text. The window shows the button in a multiline text, where the text can be long.</summary>
    public override void Clear()
    {
        if (!Required)
        {
            Value = string.Empty;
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
