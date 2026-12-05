using System;
using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Validation;

/// <summary>
/// Which fields count as active. A field in a group with a switch is active only while the switch is on. Every other field,
/// and the switch itself, is always active. The reader, the rules for the input and the window all use it, so they agree.
/// </summary>
internal sealed class FieldActivity
{
    private readonly Dictionary<string, string> _switchOfField = new(StringComparer.Ordinal);

    public FieldActivity(ConfigDescription description)
    {
        foreach (Node node in Guard.NotNull(description, nameof(description)).AllNodes())
        {
            if (node is GroupNode { Switch: { } groupSwitch } group)
            {
                foreach (FieldNode child in group.Children)
                {
                    _switchOfField[child.Key] = groupSwitch.Key;
                }
            }
        }
    }

    /// <summary>The key of the switch that turns the field on or off, or <c>null</c> if the field is always active.</summary>
    public string? SwitchKeyOf(FieldNode field) =>
        _switchOfField.TryGetValue(Guard.NotNull(field, nameof(field)).Key, out string? switchKey) ? switchKey : null;

    /// <summary>True if the field is active for these values.</summary>
    public bool IsActive(FieldNode field, ConfigValues values) =>
        SwitchKeyOf(field) is not { } switchKey || (bool)Guard.NotNull(values, nameof(values))[switchKey]!;
}
