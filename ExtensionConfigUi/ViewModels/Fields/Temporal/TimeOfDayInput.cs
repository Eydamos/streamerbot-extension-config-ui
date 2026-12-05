using System;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;
using ExtensionConfigUi.ViewModels.Support;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>
/// The input of a time of day as two numbers: hours and minutes. The window binds to it directly, and a field that holds it
/// listens to its changes. A stored time can have seconds, which the window cannot edit. They stay in the value as long as
/// the user does not change the hours or the minutes.
/// </summary>
internal sealed class TimeOfDayInput : ObservableObject
{
    private TimeSpan? _original;
    private bool _isEdited;
    private long? _hours;
    private long? _minutes;

    public long? Hours
    {
        get => _hours;
        set => Edit(ref _hours, value);
    }

    public long? Minutes
    {
        get => _minutes;
        set => Edit(ref _minutes, value);
    }

    public bool IsEmpty => _hours is null && _minutes is null;

    /// <summary>The raw input as one text.</summary>
    public string Signature => _hours + ":" + _minutes;

    /// <summary>The time, or <c>null</c> if both numbers are empty. A missing number counts as 0. Only valid if there is no problem.</summary>
    public TimeSpan? Value
    {
        get
        {
            if (IsEmpty)
            {
                return null;
            }

            return !_isEdited && _original.HasValue
                ? _original
                : new TimeSpan((int)(_hours ?? 0), (int)(_minutes ?? 0), 0);
        }
    }

    /// <summary>Sets the time that the window opens with. It counts as not edited.</summary>
    public void Load(TimeSpan? value)
    {
        _original = value;
        _isEdited = false;
        _hours = value?.Hours;
        _minutes = value?.Minutes;
        Raise(nameof(Hours), nameof(Minutes));
    }

    /// <summary>Empties both numbers.</summary>
    public void Clear()
    {
        _original = null;
        _isEdited = true;
        _hours = null;
        _minutes = null;
        Raise(nameof(Hours), nameof(Minutes));
    }

    /// <summary>The error of a number that is outside its limit (hours 0 to 23, minutes 0 to 59), or <c>null</c>.</summary>
    public InputError? FindProblem(string key) =>
        TimePartRules.Check(key, _hours ?? 0, TimePartRules.MaxHoursOfTime)
        ?? TimePartRules.Check(key, _minutes ?? 0, TimePartRules.MaxMinutesOrSeconds);

    private void Edit(
        ref long? number,
        long? value,
        [System.Runtime.CompilerServices.CallerMemberName] string? name = null
    )
    {
        if (Set(ref number, value, name))
        {
            _isEdited = true;
        }
    }
}
