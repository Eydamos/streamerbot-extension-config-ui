using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.ViewModels.Support;

namespace ExtensionConfigUi.ViewModels.Fields.Choices;

/// <summary>One option of a choice or a multiple choice, with its label in the language of the user.</summary>
internal sealed class OptionViewModel : ObservableObject
{
    private bool _isSelected;
    private bool _isEnabled = true;
    private bool _isVisible = true;

    public OptionViewModel(string value, string label)
    {
        Value = Guard.NotNull(value, nameof(value));
        Label = Guard.NotNull(label, nameof(label));
    }

    /// <summary>The value that is stored. It is the same in every language.</summary>
    public string Value { get; }

    public string Label { get; }

    /// <summary>The view models of the options of a field, with their labels in the culture.</summary>
    public static List<OptionViewModel> ListOf(IEnumerable<ChoiceOption> options, CultureInfo culture) =>
        options.Select(option => new OptionViewModel(option.Value, option.Label.Resolve(culture))).ToList();

    /// <summary>The option is chosen. Only a multiple choice uses this.</summary>
    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }

    /// <summary>False if the search of the multiple choice does not find the option. The window hides it then.</summary>
    public bool IsVisible
    {
        get => _isVisible;
        set => Set(ref _isVisible, value);
    }

    /// <summary>False if the option cannot be chosen, because the maximum number of options is chosen already.</summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set => Set(ref _isEnabled, value);
    }
}
