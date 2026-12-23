using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.ViewModels.Fields;

/// <summary>A switch. The switch in the head of a group is also a bool field.</summary>
internal sealed class BoolFieldViewModel : FieldViewModel
{
    private bool _value;

    public BoolFieldViewModel(BoolFieldNode node, UiLocalizer localizer)
        : base(node, localizer)
    {
        AsCheckbox = node.AsCheckbox;
    }

    /// <summary>The window shows a check box instead of a toggle.</summary>
    public bool AsCheckbox { get; }

    public bool Value
    {
        get => _value;
        set
        {
            if (Set(ref _value, value))
            {
                Refresh();
            }
        }
    }

    protected override string InputSignature => _value ? "true" : "false";

    protected override object? ReadValue() => _value;

    protected override void LoadInput(object? value) => Value = value is true;
}
