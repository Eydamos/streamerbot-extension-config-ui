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
    private readonly UiLocalizer _localizer;

    // The notices of the last failed save. A new failure replaces them, so the info bar does not repeat itself.
    private readonly List<FormNotice> _saveFailureNotices = new();
    private readonly Dictionary<FieldViewModel, (PageViewModel? Page, GroupViewModel? Group)> _places = new();

    // The folder of each page, or null for a page at the top.
    private readonly Dictionary<PageViewModel, PageViewModel?> _folders = new();
    private readonly PageSelection _selection;

    public ConfigFormViewModel(
        ConfigDescription description,
        UiLocalizer localizer,
        IReadOnlyList<NodeViewModel> roots,
        IReadOnlyList<FieldViewModel> fields,
        Action onSave,
        Action onCancel,
        PageSelection? selection = null
    )
    {
        _selection = selection ?? new PageSelection();
        _selection.Changed += OnSelectionChanged;
        _description = Guard.NotNull(description, nameof(description));
        Roots = Guard.NotNull(roots, nameof(roots));
        Pages = roots.OfType<PageViewModel>().ToList();
        Fields = Guard.NotNull(fields, nameof(fields));
        _localizer = Guard.NotNull(localizer, nameof(localizer));
        SaveText = localizer.Get(ButtonKeys.Save);
        CancelText = localizer.Get(ButtonKeys.Cancel);
        Title = TitleCase.Of(description, localizer.Culture);
        SaveCommand = new RelayCommand(Guard.NotNull(onSave, nameof(onSave)));
        CancelCommand = new RelayCommand(Guard.NotNull(onCancel, nameof(onCancel)));
        foreach (NodeViewModel root in roots)
        {
            Index(root, null, null);
        }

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
        get => _selection.Selected;
        set => _selection.Select(value);
    }

    /// <summary>The messages in the info bar: warnings of reading, notes about the version and errors of saving.</summary>
    public ObservableCollection<FormNotice> Notices { get; } = new();

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    /// <summary>The user changed something after the window opened. It decides whether closing asks first.</summary>
    public bool HasChangesSinceOpen => Fields.Any(input => input.HasChangesSinceOpen);

    /// <summary>A check found an error. The window scrolls to the field.</summary>
    public event Action<FieldViewModel>? FirstErrorShown;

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
            FirstErrorShown?.Invoke(first);
        }

        return first;
    }

    /// <summary>
    /// Shows why saving failed and the warnings of the write in the info bar. They replace the notices of an earlier failed
    /// save.
    /// </summary>
    public void ShowSaveFailure(string message, IEnumerable<ConfigWarning> warnings)
    {
        foreach (FormNotice old in _saveFailureNotices)
        {
            Notices.Remove(old);
        }

        _saveFailureNotices.Clear();
        _saveFailureNotices.Add(new FormNotice(NoticeSeverity.Error, _localizer.Get(NoticeKeys.SaveFailed, message)));
        _saveFailureNotices.AddRange(
            warnings.Select(warning => NoticeBuilder.FromWarning(warning, _description, _localizer))
        );
        AddNotices(_saveFailureNotices);
    }

    /// <summary>
    /// Adds messages to the info bar. Errors stand before warnings, and warnings before notes. Within one kind, the new
    /// messages stand on top, in the order they are given in.
    /// </summary>
    public void AddNotices(IEnumerable<FormNotice> notices)
    {
        // From the last to the first, so that each one lands above the one that was inserted before it.
        foreach (FormNotice notice in Guard.NotNull(notices, nameof(notices)).Reverse())
        {
            int index = 0;
            while (index < Notices.Count && Notices[index].Severity > notice.Severity)
            {
                index++;
            }

            Notices.Insert(index, notice);
        }
    }

    /// <summary>
    /// Takes the values out of the fields. It returns <c>false</c> and shows the first error if a field is not valid. A field
    /// of a group that is off keeps its value, or the value it had when the window opened if its input is no value or
    /// breaks a rule.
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
            // Only an inactive field can still break a rule here, ValidateAll stops the active ones.
            object? value =
                field.TryGetValue(out object? current) && InputRules.Check(field.Node, current) is null
                    ? current
                    : field.OpenValue;
            pairs.Add(new KeyValuePair<string, object?>(field.Key, value));
        }

        var built = new ConfigValues(_description, pairs);

        // The last check, on the values themselves. The fields found no error, so this never fails, unless a field and its
        // rules disagree.
        if (FormRules.CheckAll(_description, built).Count > 0)
        {
            return false;
        }

        values = built;
        return true;
    }

    /// <summary>
    /// Chooses the page to start on: the first page with a field that has an error or a warning of its own, or else the first
    /// page that holds fields. The group of that field is opened.
    /// </summary>
    public void SelectStartPage(IReadOnlyCollection<string> fieldKeysWithWarning)
    {
        Guard.NotNull(fieldKeysWithWarning, nameof(fieldKeysWithWarning));
        FieldViewModel? target = Fields.FirstOrDefault(field =>
            field.Error is not null || fieldKeysWithWarning.Contains(field.Key)
        );
        if (target is not null)
        {
            Reveal(target);
            return;
        }

        SelectedPage = FirstLeafPage(Roots);
    }

    /// <summary>Shows a field: selects its page and opens its group.</summary>
    public void Reveal(FieldViewModel field)
    {
        if (
            !_places.TryGetValue(
                Guard.NotNull(field, nameof(field)),
                out (PageViewModel? Page, GroupViewModel? Group) place
            )
        )
        {
            return;
        }

        if (place.Page is not null)
        {
            SelectedPage = place.Page;
        }

        if (place.Group is not null)
        {
            place.Group.IsExpanded = true;
        }
    }

    private static PageViewModel? FirstLeafPage(IEnumerable<NodeViewModel> nodes)
    {
        foreach (PageViewModel page in nodes.OfType<PageViewModel>())
        {
            PageViewModel? leaf = page.IsFolder ? FirstLeafPage(page.Children) : page;
            if (leaf is not null)
            {
                return leaf;
            }
        }

        return null;
    }

    private void Show(PageViewModel page)
    {
        if (page.IsFolder)
        {
            page.IsExpanded = true;
        }

        for (PageViewModel? folder = FolderOf(page); folder is not null; folder = FolderOf(folder))
        {
            folder.IsExpanded = true;
        }
    }

    private PageViewModel? FolderOf(PageViewModel page) =>
        _folders.TryGetValue(page, out PageViewModel? folder) ? folder : null;

    private void Index(NodeViewModel node, PageViewModel? page, GroupViewModel? group)
    {
        switch (node)
        {
            case PageViewModel pageNode:
                _folders[pageNode] = page;
                foreach (NodeViewModel child in pageNode.Children)
                {
                    Index(child, pageNode, null);
                }

                break;
            case GroupViewModel groupNode:
                if (groupNode.Switch is not null)
                {
                    _places[groupNode.Switch] = (page, null);
                }

                foreach (FieldViewModel field in groupNode.Fields)
                {
                    _places[field] = (page, groupNode);
                }

                break;
            case FieldViewModel field:
                _places[field] = (page, group);
                break;
        }
    }

    // The form, the navigation or a card of a folder selected a page.
    private void OnSelectionChanged(object? sender, EventArgs e)
    {
        Raise(nameof(SelectedPage));
        if (_selection.Selected is { } page)
        {
            Show(page);
        }
    }

    private void OnFieldChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(FieldViewModel.HasChangesSinceOpen))
        {
            Raise(nameof(HasChangesSinceOpen));
        }
    }
}
