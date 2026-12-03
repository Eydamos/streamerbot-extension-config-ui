using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using ExtensionConfigUi.ViewModels.Structure;
using ExtensionConfigUi.ViewModels.Support;

namespace ExtensionConfigUi.ViewModels.Fields;

/// <summary>
/// The input of one field in the window. It holds what the user typed or chose, checks it against the rules of the field
/// and knows two things about it: whether the user changed it since the window opened (<see cref="HasChangesSinceOpen"/>)
/// and whether it differs from what is stored (<see cref="DiffersFromStored"/>).
/// </summary>
internal abstract class FieldViewModel : NodeViewModel
{
    private InputError? _error;
    private bool _isActive = true;
    private bool _isTouched;
    private bool _isNew;
    private bool _hasStored;
    private bool _forcedChanged;
    private object? _storedValue;
    private object? _openState;
    private object? _openValue;
    private ICommand? _clearCommand;

    protected FieldViewModel(FieldNode node, UiText text)
        : base(Guard.NotNull(node, nameof(node)).Key, text)
    {
        Node = node;
        Texts = Guard.NotNull(text, nameof(text));
        Label = node.Label.Resolve(text.Culture);
        Help = node.Help?.Resolve(text.Culture);
    }

    public FieldNode Node { get; }

    public string Label { get; }

    public string? Help { get; }

    public bool Required => Node.Required;

    /// <summary>The texts of the library, in the language of the user.</summary>
    protected UiText Texts { get; }

    /// <summary>
    /// False while the switch of the group of the field is off. An inactive field is not checked and shows no error, but it
    /// keeps its value.
    /// </summary>
    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (Set(ref _isActive, value))
            {
                Refresh();
            }
        }
    }

    /// <summary>True if the field is missing in the stored values, because it was added after they were saved.</summary>
    public bool IsNew => _isNew;

    /// <summary>True after the user left the field, or after the user tried to save. Only then the field shows its error.</summary>
    public bool IsTouched => _isTouched;

    /// <summary>The error that the window shows at the field, or <c>null</c>.</summary>
    public InputError? Error => _isTouched && _isActive ? _error : null;

    public string? ErrorText => Error is null ? null : InputErrorText.Of(Texts, Error);

    /// <summary>The user changed the field after the window opened. Changing it and changing it back is no change.</summary>
    public bool HasChangesSinceOpen => !StateEquals(CurrentState(), _openState);

    /// <summary>The field differs from the stored value. Without a stored value every field differs.</summary>
    public bool DiffersFromStored => !_hasStored || _forcedChanged || !StateEquals(CurrentState(), _storedValue);

    /// <summary>The window shows a button that empties the field. Only an optional field has it, a required field must keep a value.</summary>
    public bool CanClear => !Required;

    /// <summary>The text of the button that empties the field (the tool tip).</summary>
    public string ClearText => Texts.Get(ControlKeys.ClearButton);

    /// <summary>Empties the field. The button of <see cref="CanClear"/> runs it.</summary>
    public ICommand ClearCommand => _clearCommand ??= new RelayCommand(Clear);

    /// <summary>The value at the time the window opened, or <c>null</c> if the field was empty or not valid.</summary>
    public object? OpenValue => _openValue;

    /// <summary>
    /// The value in the type of <c>ConfigValues</c>, or <c>false</c> if the input is not a value (for example a text that is no
    /// number). A value can still break a rule, <see cref="Error"/> tells that.
    /// </summary>
    public bool TryGetValue(out object? value)
    {
        if (FindInputProblem() is not null)
        {
            value = null;
            return false;
        }

        value = ReadValue();
        return true;
    }

    /// <summary>Empties the field. A type of field that cannot be empty (text, bool, multiple choice) does nothing.</summary>
    public virtual void Clear() { }

    /// <summary>
    /// Sets the value that the window opens with. What the field holds now counts as "not changed". A value that breaks a rule
    /// (for example one that is stored from an older description) shows its error at once. An empty required field does not:
    /// it shows its error only after the user left it or tried to save.
    /// </summary>
    public void Load(object? value)
    {
        LoadInput(value);
        _openState = CurrentState();
        _openValue = FindInputProblem() is null ? ReadValue() : null;
        if (CheckInput() is { Code: not InputErrorCode.Required })
        {
            _isTouched = true;
        }

        Refresh();
    }

    /// <summary>
    /// Tells the field what is stored. <paramref name="forcedChanged"/> marks a value that was replaced while loading. The marks
    /// "new" and "changed" only exist if something is stored: on the first start every field would have them.
    /// </summary>
    public void SetBaseline(bool hasStored, object? storedValue, bool forcedChanged, bool isNew)
    {
        _hasStored = hasStored;
        _storedValue = storedValue;
        _forcedChanged = forcedChanged;
        _isNew = isNew;
        Refresh();
    }

    /// <summary>Marks the field as touched, so it shows its error. The user has left it, or tried to save.</summary>
    public void Touch()
    {
        _isTouched = true;
        OnTouched();
        Refresh();
    }

    /// <summary>Touches the field and returns its error, or <c>null</c> if it is valid or inactive.</summary>
    public InputError? Validate()
    {
        Touch();
        return Error;
    }

    /// <summary>The value of the input in the type of <c>ConfigValues</c>. Only called if the input has no problem.</summary>
    protected abstract object? ReadValue();

    /// <summary>The raw input as one text. Two different invalid inputs differ in it, so they count as different states.</summary>
    protected abstract string InputSignature { get; }

    protected abstract void LoadInput(object? value);

    /// <summary>An error that makes the input no value at all, such as a text that is no number. <c>null</c> if there is none.</summary>
    protected virtual InputError? FindInputProblem() => null;

    /// <summary>Called when the field is touched. A field can show its value in the normal form now.</summary>
    protected virtual void OnTouched() { }

    private InputError? CheckInput() => FindInputProblem() ?? InputRules.Check(Node, ReadValue());

    private object? CurrentState() => FindInputProblem() is null ? ReadValue() : new InvalidInput(InputSignature);

    /// <summary>Checks the input again and reports what changed. The field calls this after every change of its input.</summary>
    protected void Refresh()
    {
        _error = CheckInput();
        HasError = Error is not null;
        HasNew = _hasStored && _isNew;
        HasChanged = _hasStored && DiffersFromStored;
        Raise(
            nameof(Error),
            nameof(ErrorText),
            nameof(IsNew),
            nameof(IsTouched),
            nameof(HasChangesSinceOpen),
            nameof(DiffersFromStored)
        );
    }

    private static bool StateEquals(object? first, object? second) =>
        first is IReadOnlyList<string> firstList && second is IReadOnlyList<string> secondList
            ? firstList.SequenceEqual(secondList)
            : Equals(first, second);

    private sealed record InvalidInput(string Signature);
}
