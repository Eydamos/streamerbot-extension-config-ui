using System;
using System.Runtime.CompilerServices;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.ViewModels.Support;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>
/// The base of the inputs that type a time or a duration as separate numbers. A stored value can have parts that the window
/// cannot edit (seconds of a time, fractions of a second). It keeps its exact value as long as the user changes no part.
/// </summary>
internal abstract class TimePartsInput : ObservableObject
{
    private TimeSpan? _original;
    private bool _isEdited;

    /// <summary>The exact stored value, or <c>null</c> if there is none or the user changed a part.</summary>
    /// <summary>All parts as one text. Two different inputs differ in it, so they count as different states.</summary>
    public abstract string Signature { get; }

    /// <summary>The time of the parts, or <c>null</c> if all are empty.</summary>
    public abstract TimeSpan? Value { get; }

    public abstract void Load(TimeSpan? value);

    public abstract void Clear();

    /// <summary>The first part that is outside its limit, as an error of the field with this key, or <c>null</c>.</summary>
    public abstract InputError? FindProblem(string key);

    protected TimeSpan? Unedited => _isEdited ? null : _original;

    /// <summary>Remembers the value that the window opens with. It counts as not edited.</summary>
    protected void Open(TimeSpan? value)
    {
        _original = value;
        _isEdited = false;
    }

    /// <summary>Forgets the stored value. The parts are empty now, and that is what the user chose.</summary>
    protected void Empty()
    {
        _original = null;
        _isEdited = true;
    }

    /// <summary>Sets a part that the user typed. A new number counts as a change of the value.</summary>
    protected void Edit(ref long? part, long? value, [CallerMemberName] string? name = null)
    {
        if (part == value)
        {
            return;
        }

        // The mark comes first: the change event makes the field read the value, and it must see the edit.
        _isEdited = true;
        Set(ref part, value, name);
    }
}
