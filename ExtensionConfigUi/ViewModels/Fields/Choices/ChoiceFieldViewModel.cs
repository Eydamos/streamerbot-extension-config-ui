using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.ViewModels.Fields.Choices;

/// <summary>A choice of one option.</summary>
internal sealed class ChoiceFieldViewModel : FieldViewModel
{
    private string? _selectedValue;

    public ChoiceFieldViewModel(ChoiceFieldNode node, UiLocalizer localizer)
        : base(node, localizer)
    {
        Options = OptionViewModel.ListOf(node.Options, localizer.Culture);
    }

    public IReadOnlyList<OptionViewModel> Options { get; }

    /// <summary>The stored value of the chosen option, or <c>null</c> if nothing is chosen.</summary>
    public string? SelectedValue
    {
        get => _selectedValue;
        set
        {
            if (Set(ref _selectedValue, value))
            {
                Refresh();
            }
        }
    }

    /// <summary>Empties the choice. Only an optional field has a button for it.</summary>
    public override void Clear() => SelectedValue = null;

    protected override string InputSignature => _selectedValue ?? string.Empty;

    protected override object? ReadValue() => _selectedValue;

    protected override void LoadInput(object? value) => SelectedValue = (string?)value;
}
