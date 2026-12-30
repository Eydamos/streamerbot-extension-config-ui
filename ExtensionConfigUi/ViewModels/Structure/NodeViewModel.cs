using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Support;

namespace ExtensionConfigUi.ViewModels.Structure;

/// <summary>
/// Everything that stands in the window: a field, a group or a page. It carries the three marks that the window shows
/// next to it. A container shows the marks of everything inside it, so a closed group or a page in the navigation tells
/// where something needs attention.
/// </summary>
internal abstract class NodeViewModel : ObservableObject
{
    private bool _hasError;
    private bool _hasNew;
    private bool _hasChanged;

    protected NodeViewModel(string key, UiLocalizer localizer)
    {
        Key = Guard.NotNull(key, nameof(key));
        Marks = new MarkTexts(localizer);
    }

    public string Key { get; }

    /// <summary>The texts of the marks of this node: the badge "New", and the names of the error and the change.</summary>
    public MarkTexts Marks { get; }

    /// <summary>An error is shown on this field, or on a field inside this container.</summary>
    public bool HasError
    {
        get => _hasError;
        protected set => Set(ref _hasError, value);
    }

    /// <summary>This field, or a field inside this container, is not in the stored values yet (it was added later).</summary>
    public bool HasNew
    {
        get => _hasNew;
        protected set => Set(ref _hasNew, value);
    }

    /// <summary>This field, or a field inside this container, differs from the stored values.</summary>
    public bool HasChanged
    {
        get => _hasChanged;
        protected set => Set(ref _hasChanged, value);
    }
}
