using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Validation.Input.Rules;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Notices;
using ExtensionConfigUi.ViewModels.Structure;
using ExtensionConfigUi.ViewModels.Support;

namespace ExtensionConfigUi.ViewModels.Form;

/// <summary>
/// The whole form in the window: the pages (if there are any), the fields, the messages and the buttons. It knows whether
/// the user changed anything, checks all fields when the user saves, and takes the values back out of the fields.
/// </summary>
internal sealed class ConfigFormViewModel : ObservableObject
{
    private readonly ConfigDescription _description;
    private readonly UiText _text;

    // How many notices at the end of the list belong to the last failed save. A new failure replaces them, so the info bar does
    // not repeat itself.
    private int _saveFailureCount;

    private readonly FormNavigation _navigation;

    public ConfigFormViewModel(
        ConfigDescription description,
        UiText text,
        IReadOnlyList<NodeViewModel> roots,
        IReadOnlyList<FieldViewModel> fields,
        Action onSave,
        Action onCancel,
        FormNavigation navigation
    )
    {
        _navigation = Guard.NotNull(navigation, nameof(navigation));
        navigation.Selection.Changed += (_, _) => Raise(nameof(SelectedPage));
        _description = Guard.NotNull(description, nameof(description));
        Roots = Guard.NotNull(roots, nameof(roots));
        Pages = roots.OfType<PageViewModel>().ToList();
        Fields = Guard.NotNull(fields, nameof(fields));
        _text = Guard.NotNull(text, nameof(text));
        SaveText = text.Get(ButtonKeys.Save);
        CancelText = text.Get(ButtonKeys.Cancel);
        Title = TitleCase.Of(description, text.Culture);
        SaveCommand = new RelayCommand(Guard.NotNull(onSave, nameof(onSave)));
        CancelCommand = new RelayCommand(Guard.NotNull(onCancel, nameof(onCancel)));
        foreach (FieldViewModel field in fields)
        {
            field.PropertyChanged += OnFieldChanged;
        }
    }

    public string Title { get; }

    /// <summary>The text of the buttons, in the language of the user.</summary>
    public string SaveText { get; }

    public string CancelText { get; }

    /// <summary>The pages of the navigation, or the fields and groups of the form if the config has no pages.</summary>
    public IReadOnlyList<NodeViewModel> Roots { get; }

    /// <summary>All fields in the order they are defined in, also the switches of groups.</summary>
    public IReadOnlyList<FieldViewModel> Fields { get; }

    /// <summary>The pages at the top of the navigation. Empty if the config has no pages.</summary>
    public IReadOnlyList<PageViewModel> Pages { get; }

    public bool HasPages => Pages.Count > 0;

    /// <summary>
    /// The page that the window shows. It is <c>null</c> if the config has no pages. The selected page is marked in the
    /// navigation, and its folder is open. A selected folder is open too, so the navigation shows its pages.
    /// </summary>
    public PageViewModel? SelectedPage
    {
        get => _navigation.Selection.Selected;
        set => _navigation.Selection.Select(value);
    }

    /// <summary>The messages in the info bar: warnings of reading, notes about the version and errors of saving.</summary>
    public ObservableCollection<FormNotice> Notices { get; } = new();

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    /// <summary>The user changed something after the window opened. It decides whether closing asks first.</summary>
    public bool HasChangesSinceOpen => Fields.Any(input => input.HasChangesSinceOpen);

    /// <summary>Something differs from what is stored.</summary>
    public bool DiffersFromStored => Fields.Any(input => input.DiffersFromStored);

    /// <summary>
    /// Touches and checks all active fields. The first field with an error is shown: its page is selected and its group
    /// is opened. Returns that field, or <c>null</c> if all fields are valid.
    /// </summary>
    public FieldViewModel? ValidateAll()
    {
        FieldViewModel? first = null;
        foreach (FieldViewModel field in Fields)
        {
            if (field.Validate() is not null && first is null)
            {
                first = field;
            }
        }

        if (first is not null)
        {
            Reveal(first);
        }

        return first;
    }

    /// <summary>
    /// Shows why saving failed and the warnings of the write in the info bar. They replace the notices of an earlier failed
    /// save.
    /// </summary>
    public void ShowSaveFailure(string reason, IEnumerable<ConfigWarning> warnings)
    {
        for (; _saveFailureCount > 0; _saveFailureCount--)
        {
            Notices.RemoveAt(Notices.Count - 1);
        }

        var failure = new List<FormNotice> { new(NoticeSeverity.Error, _text.Get(NoticeKeys.SaveFailed, reason)) };
        failure.AddRange(warnings.Select(warning => NoticeBuilder.FromWarning(warning, _description, _text)));
        foreach (FormNotice notice in failure)
        {
            Notices.Add(notice);
        }

        _saveFailureCount = failure.Count;
    }

    /// <summary>
    /// Takes the values out of the fields. It returns <c>false</c> and shows the first error if a field is not valid. A field
    /// of a group that is off keeps its value, or the value it had when the window opened if its input is no value.
    /// </summary>
    public bool TryBuildValues(out ConfigValues values)
    {
        values = ConfigValues.Defaults(_description);
        if (ValidateAll() is not null)
        {
            return false;
        }

        var pairs = new List<KeyValuePair<string, object?>>();
        foreach (FieldViewModel field in Fields)
        {
            object? value = field.TryGetValue(out object? current) ? current : field.OpenValue;
            pairs.Add(new KeyValuePair<string, object?>(field.Key, value));
        }

        values = new ConfigValues(_description, pairs);
        return true;
    }

    /// <summary>
    /// Chooses the page to start on: the first page with a field that has an error or a warning of its own, or else the first
    /// page that holds fields. The group of that field is opened.
    /// </summary>
    public void SelectStartPage(IReadOnlyCollection<string> fieldKeysWithWarning)
    {
        Guard.NotNull(fieldKeysWithWarning, nameof(fieldKeysWithWarning));
        _navigation.SelectStartPage(
            Fields.FirstOrDefault(field => field.Error is not null || fieldKeysWithWarning.Contains(field.Key))
        );
    }

    /// <summary>Shows a field: selects its page and opens its group.</summary>
    public void Reveal(FieldViewModel field) => _navigation.Reveal(field);

    private void OnFieldChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(FieldViewModel.HasChangesSinceOpen) or nameof(FieldViewModel.DiffersFromStored))
        {
            Raise(nameof(HasChangesSinceOpen), nameof(DiffersFromStored));
        }
    }
}
