using System;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.ViewModels.Fields;

/// <summary>
/// Remembers what a field held when the window opened and what is stored, and tells whether the field differs from them. The
/// field gives its current state, the tracker only compares.
/// </summary>
internal sealed class ChangeTracker
{
    private readonly Func<object?, object?, bool> _sameState;
    private StoredBaseline? _baseline;
    private object? _openState;

    /// <param name="sameState">Tells if two states of the field are equal. A field with a list as its value compares the items.</param>
    public ChangeTracker(Func<object?, object?, bool> sameState)
    {
        _sameState = Guard.NotNull(sameState, nameof(sameState));
    }

    /// <summary>True if something is stored. Without it, no field is "new" or "changed".</summary>
    public bool HasStored => _baseline is not null;

    public bool IsNew => _baseline?.IsNew ?? false;

    /// <summary>Remembers the state that the window opens with.</summary>
    public void Open(object? state) => _openState = state;

    /// <summary>Remembers what is stored, or <c>null</c> if nothing is.</summary>
    public void Store(StoredBaseline? baseline) => _baseline = baseline;

    /// <summary>The field is not in the state that it had when the window opened. Changing it and changing it back is no change.</summary>
    public bool HasChangesSinceOpen(object? currentState) => !_sameState(currentState, _openState);

    /// <summary>The field differs from the stored value. Without a stored value every field differs.</summary>
    public bool DiffersFromStored(object? currentState) =>
        _baseline is null || _baseline.WasReplaced || !_sameState(currentState, _baseline.Value);
}
