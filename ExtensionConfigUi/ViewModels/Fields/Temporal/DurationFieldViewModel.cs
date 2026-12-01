using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Rules;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>
/// A duration, typed as days (only with <c>AllowDays</c>), hours, minutes and seconds. Without days, the hours have no
/// limit, so 48 hours is a valid input. A stored duration keeps its exact value as long as the user changes no part.
/// </summary>
internal sealed class DurationFieldViewModel : FieldViewModel
{
    private static readonly long _maxDays = TimeSpan.MaxValue.Days;
    private static readonly long _maxHours = (long)TimeSpan.MaxValue.TotalHours;

    private readonly DurationFieldNode _node;
    private TimeSpan? _original;
    private bool _isEdited;
    private long? _days;
    private long? _hours;
    private long? _minutes;
    private long? _seconds;

    public DurationFieldViewModel(DurationFieldNode node, UiText text)
        : base(node, text)
    {
        _node = node;
        Units = new UnitLabels(text, TimePartRules.MaxHoursOf(node) ?? _maxHours);
    }

    /// <summary>The names of the parts, for the labels next to the numbers.</summary>
    public UnitLabels Units { get; }

    public bool AllowDays => _node.AllowDays;

    public long? Days
    {
        get => _days;
        set => Change(ref _days, value, nameof(Days));
    }

    public long? Hours
    {
        get => _hours;
        set => Change(ref _hours, value, nameof(Hours));
    }

    public long? Minutes
    {
        get => _minutes;
        set => Change(ref _minutes, value, nameof(Minutes));
    }

    public long? Seconds
    {
        get => _seconds;
        set => Change(ref _seconds, value, nameof(Seconds));
    }

    private bool IsEmpty => _days is null && _hours is null && _minutes is null && _seconds is null;

    /// <summary>Empties the duration. Only an optional field has a button for it.</summary>
    public override void Clear()
    {
        _days = _hours = _minutes = _seconds = null;
        _original = null;
        _isEdited = true;
        Raise(nameof(Days), nameof(Hours), nameof(Minutes), nameof(Seconds));
        Refresh();
    }

    protected override string InputSignature => _days + ":" + _hours + ":" + _minutes + ":" + _seconds;

    protected override InputError? FindInputProblem() =>
        TimePartRules.Check(Key, _days ?? 0, _node.AllowDays ? _maxDays : 0)
        ?? TimePartRules.Check(Key, _hours ?? 0, TimePartRules.MaxHoursOf(_node) ?? _maxHours)
        ?? TimePartRules.Check(Key, _minutes ?? 0, TimePartRules.MaxMinutesOrSeconds)
        ?? TimePartRules.Check(Key, _seconds ?? 0, TimePartRules.MaxMinutesOrSeconds);

    protected override object? ReadValue()
    {
        if (IsEmpty)
        {
            return null;
        }

        if (!_isEdited && _original.HasValue)
        {
            return _original;
        }

        // Days and hours are limited so that one of them fits, together they can still be too long.
        try
        {
            long seconds = checked((((_days ?? 0) * 24 + (_hours ?? 0)) * 60 + (_minutes ?? 0)) * 60 + (_seconds ?? 0));
            return TimeSpan.FromSeconds(seconds);
        }
        catch (OverflowException)
        {
            return TimeSpan.MaxValue;
        }
    }

    protected override void LoadInput(object? value)
    {
        var duration = (TimeSpan?)value;
        _original = duration;
        _isEdited = false;
        _days = duration.HasValue && _node.AllowDays ? duration.Value.Days : null;
        _hours = duration.HasValue ? (_node.AllowDays ? duration.Value.Hours : (long)duration.Value.TotalHours) : null;
        _minutes = duration?.Minutes;
        _seconds = duration?.Seconds;
        Raise(nameof(Days), nameof(Hours), nameof(Minutes), nameof(Seconds));
    }

    private void Change(ref long? field, long? value, string propertyName)
    {
        if (field == value)
        {
            return;
        }

        field = value;
        _isEdited = true;
        Raise(propertyName);
        Refresh();
    }
}
