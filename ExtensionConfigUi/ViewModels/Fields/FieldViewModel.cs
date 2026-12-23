using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
    private object? _state;
    private bool _isActive = true;
    private readonly ChangeTracker _changes;
    private ICommand? _clearCommand;

    protected FieldViewModel(FieldNode node, UiLocalizer localizer)
        : base(Guard.NotNull(node, nameof(node)).Key, localizer)
    {
        _changes = new ChangeTracker(SameState);
        Node = node;
        Localizer = Guard.NotNull(localizer, nameof(localizer));
        Label = node.Label.Resolve(localizer.Culture);
        Help = node.Help?.Resolve(localizer.Culture);
    }

    public FieldNode Node { get; }

    public string Label { get; }

    public string? Help { get; }

    public bool Required => Node.Required;

    /// <summary>The texts of the library, in the language of the user.</summary>
    protected UiLocalizer Localizer { get; }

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

    /// <summary>True after the user left the field, or after the user tried to save. Only then the field shows its error.</summary>
    public bool IsTouched { get; private set; }

    /// <summary>The error that the window shows at the field, or <c>null</c>.</summary>
    public InputError? Error => IsTouched && _isActive ? _error : null;

    public string? ErrorText => Error is null ? null : InputErrorText.Of(Localizer, Error);

    /// <summary>The user changed the field after the window opened. Changing it and changing it back is no change.</summary>
    public bool HasChangesSinceOpen => _changes.HasChangesSinceOpen(_state);

    /// <summary>The field differs from the stored value. Without a stored value every field differs.</summary>
    public bool DiffersFromStored => _changes.DiffersFromStored(_state);

    /// <summary>The window shows a button that empties the field. Only an optional field has it, a required field must keep a value.</summary>
    public bool CanClear => !Required;

    /// <summary>The text of the button that empties the field (the tool tip).</summary>
    public string ClearText => Localizer.Get(ControlKeys.ClearButton);

    /// <summary>Empties the field. The button of <see cref="CanClear"/> runs it.</summary>
    public ICommand ClearCommand => _clearCommand ??= new RelayCommand(ClearIfAllowed);

    /// <summary>The value at the time the window opened, or <c>null</c> if the field was empty or not valid.</summary>
    public object? OpenValue { get; private set; }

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

    // A required field keeps its value, whatever calls the command.
    private void ClearIfAllowed()
    {
        if (CanClear)
        {
            Clear();
        }
    }

    /// <summary>
    /// Empties the field. A bool cannot be empty and does nothing. It does not check <see cref="Required"/>,
    /// <see cref="ClearCommand"/> does that.
    /// </summary>
    public virtual void Clear() { }

    /// <summary>
    /// Sets the value that the window opens with. What the field holds now counts as "not changed". A value that breaks a rule
    /// (for example one that is stored from an older description) shows its error at once. An empty required field does not:
    /// it shows its error only after the user left it or tried to save.
    /// </summary>
    public void Load(object? value)
    {
        LoadInput(value);
        (object? state, InputError? error) = Evaluate();
        _changes.Open(state);
        OpenValue = state is InvalidInput ? null : state;
        if (error is { Code: not InputErrorCode.Required })
        {
            IsTouched = true;
        }

        Refresh();
    }

    /// <summary>
    /// Tells the field what is stored, or <c>null</c> if nothing is. The marks "new" and "changed" only exist if something is
    /// stored: on the first start every field would have them.
    /// </summary>
    public void SetBaseline(StoredBaseline? baseline)
    {
        _changes.Store(baseline);
        Refresh();
    }

    /// <summary>Marks the field as touched, so it shows its error. The user has left it, or tried to save.</summary>
    public void Touch()
    {
        IsTouched = true;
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

    /// <summary>Tells if two values of the field are equal. A field whose value is a list compares the items.</summary>
    protected virtual bool SameState(object? first, object? second) => Equals(first, second);

    // The state of the input and its error, read once: an input that is no value has its signature as its state.
    private (object? State, InputError? Error) Evaluate()
    {
        InputError? problem = FindInputProblem();
        if (problem is not null)
        {
            return (new InvalidInput(InputSignature), problem);
        }

        object? value = ReadValue();
        return (value, InputRules.Check(Node, value));
    }

    /// <summary>Sets an input and checks it again if it changed. A field uses it in the setter of each input.</summary>
    protected bool SetInput<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!Set(ref field, value, propertyName))
        {
            return false;
        }

        Refresh();
        return true;
    }

    /// <summary>Checks the input again and reports what changed. The field calls this after every change of its input.</summary>
    protected void Refresh()
    {
        (_state, _error) = Evaluate();
        HasError = Error is not null;
        HasNew = _changes.IsNew;
        HasChanged = _changes.HasStored && DiffersFromStored;
        Raise(
            nameof(Error),
            nameof(ErrorText),
            nameof(IsTouched),
            nameof(HasChangesSinceOpen),
            nameof(DiffersFromStored)
        );
    }

    private sealed record InvalidInput(string Signature);
}
