using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>
/// The input of a duration as days (only with <c>AllowDays</c>), hours, minutes and seconds. Without days, the hours have no
/// limit, so 48 hours is a valid input. The window binds to it directly, and the field that holds it listens to its changes.
/// </summary>
internal sealed class DurationInput : TimePartsInput
{
    private readonly bool _allowDays;
    private long? _days;
    private long? _hours;
    private long? _minutes;
    private long? _seconds;

    public DurationInput(DurationFieldNode node)
    {
        _allowDays = node.AllowDays;
        MaxHours = TimePartRules.MaxHoursOf(node) ?? (long)TimeSpan.MaxValue.TotalHours;
    }

    /// <summary>The limits of the numbers. The box of a part does not go higher.</summary>
    public long MaxDays { get; } = TimeSpan.MaxValue.Days;

    /// <summary>The largest value of the hours. With days it is 23, else it is the longest duration.</summary>
    public long MaxHours { get; }

    public long MaxMinutes { get; } = TimePartRules.MaxMinutesOrSeconds;

    public long MaxSeconds { get; } = TimePartRules.MaxMinutesOrSeconds;

    public long? Days
    {
        get => _days;
        set => Edit(ref _days, value);
    }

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

    public long? Seconds
    {
        get => _seconds;
        set => Edit(ref _seconds, value);
    }

    /// <summary>The raw input as one text.</summary>
    public override string Signature => _days + ":" + _hours + ":" + _minutes + ":" + _seconds;

    private bool IsEmpty => _days is null && _hours is null && _minutes is null && _seconds is null;

    /// <summary>The duration, or <c>null</c> if all parts are empty. Only valid if there is no problem.</summary>
    public override TimeSpan? Value
    {
        get
        {
            if (IsEmpty)
            {
                return null;
            }

            if (Unedited is { } stored)
            {
                return stored;
            }

            // Days and hours are limited so that one of them fits, together they can still be too long.
            try
            {
                long seconds = checked(
                    (((_days ?? 0) * 24 + (_hours ?? 0)) * 60 + (_minutes ?? 0)) * 60 + (_seconds ?? 0)
                );
                return TimeSpan.FromSeconds(seconds);
            }
            catch (OverflowException)
            {
                return TimeSpan.MaxValue;
            }
        }
    }

    /// <summary>Sets the duration that the window opens with. It counts as not edited.</summary>
    public override void Load(TimeSpan? value)
    {
        Open(value);
        _days = value.HasValue && _allowDays ? value.Value.Days : null;
        _hours = value.HasValue ? (_allowDays ? value.Value.Hours : (long)value.Value.TotalHours) : null;
        _minutes = value?.Minutes;
        _seconds = value?.Seconds;
        Raise(nameof(Days), nameof(Hours), nameof(Minutes), nameof(Seconds));
    }

    /// <summary>Empties all parts.</summary>
    public override void Clear()
    {
        Empty();
        _days = _hours = _minutes = _seconds = null;
        Raise(nameof(Days), nameof(Hours), nameof(Minutes), nameof(Seconds));
    }

    /// <summary>The error of a part that is outside its limit, or <c>null</c>.</summary>
    public override InputError? FindProblem(string key) =>
        TimePartRules.Check(key, _days ?? 0, _allowDays ? MaxDays : 0)
        ?? TimePartRules.Check(key, _hours ?? 0, MaxHours)
        ?? TimePartRules.Check(key, _minutes ?? 0, MaxMinutes)
        ?? TimePartRules.Check(key, _seconds ?? 0, MaxSeconds);
}
