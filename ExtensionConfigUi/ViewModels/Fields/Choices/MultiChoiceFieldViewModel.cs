using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Fields.Choices;

/// <summary>A choice of several options. The value lists the chosen options in the order of the options, not of the clicks.</summary>
internal sealed class MultiChoiceFieldViewModel : FieldViewModel
{
    // From this number of options, the list of the options has a search box.
    private const int _searchFromOptionCount = 8;

    private readonly int? _maxSelected;
    private string _searchText = string.Empty;
    private bool _isSettingChosen;

    public MultiChoiceFieldViewModel(MultiChoiceFieldNode node, UiLocalizer localizer)
        : base(node, localizer)
    {
        _maxSelected = node.MaxSelected;
        AsList = node.AsList;
        Options = OptionViewModel.ListOf(node.Options, localizer.Culture);
        foreach (OptionViewModel option in Options)
        {
            option.PropertyChanged += OnOptionChanged;
        }
    }

    public IReadOnlyList<OptionViewModel> Options { get; }

    /// <summary>The window shows all options in a list instead of a drop-down.</summary>
    public bool AsList { get; }

    /// <summary>The text of the search box. It hides the options that do not contain it. The chosen options stay chosen.</summary>
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (!Set(ref _searchText, value ?? string.Empty))
            {
                return;
            }

            foreach (OptionViewModel option in Options)
            {
                option.IsVisible =
                    _searchText.Length == 0
                    || option.Label.IndexOf(_searchText, StringComparison.CurrentCultureIgnoreCase) >= 0;
            }
        }
    }

    /// <summary>The gray text in the empty search box.</summary>
    public string SearchPlaceholder => Localizer.Get(ControlKeys.SearchPlaceholder);

    public bool HasSearch => Options.Count >= _searchFromOptionCount;

    /// <summary>The text of the closed field, for example "2 selected".</summary>
    public string SummaryText
    {
        get
        {
            int count = Options.Count(option => option.IsSelected);
            return count == 0
                ? Localizer.Get(ControlKeys.NothingSelected)
                : Localizer.Get(ControlKeys.SelectedCount, count);
        }
    }

    /// <summary>Unchooses all options of an optional multiple choice.</summary>
    public override void Clear() => SetChosen(Array.Empty<string>());

    protected override bool SameState(object? first, object? second) =>
        first is IReadOnlyList<string> firstList && second is IReadOnlyList<string> secondList
            ? firstList.SequenceEqual(secondList)
            : base.SameState(first, second);

    protected override string InputSignature => string.Join("\n", ChosenValues());

    // Nothing chosen is an empty value (null), like in the stored values.
    protected override object? ReadValue()
    {
        List<string> chosen = ChosenValues();
        return chosen.Count == 0 ? null : chosen;
    }

    protected override void LoadInput(object? value) =>
        SetChosen((IReadOnlyList<string>?)value ?? Array.Empty<string>());

    private List<string> ChosenValues() =>
        Options.Where(option => option.IsSelected).Select(option => option.Value).ToList();

    // Chooses the options in one step: the dependent state and the check run once, not after each option.
    private void SetChosen(IReadOnlyList<string> chosen)
    {
        _isSettingChosen = true;
        try
        {
            foreach (OptionViewModel option in Options)
            {
                option.IsSelected = chosen.Contains(option.Value);
            }
        }
        finally
        {
            _isSettingChosen = false;
        }

        OnChosenChanged();
    }

    private void OnOptionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(OptionViewModel.IsSelected) && !_isSettingChosen)
        {
            OnChosenChanged();
        }
    }

    private void OnChosenChanged()
    {
        // At the maximum, the options that are not chosen cannot be chosen any more.
        bool isFull = _maxSelected.HasValue && Options.Count(option => option.IsSelected) >= _maxSelected.Value;
        foreach (OptionViewModel option in Options)
        {
            option.IsEnabled = !isFull || option.IsSelected;
        }

        Raise(nameof(SummaryText));
        Refresh();
    }
}
