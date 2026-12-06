using System;
using System.Windows;

namespace ExtensionConfigUi.Ui.Behaviors;

/// <summary>
/// Registers the attached property <c>Enabled</c> that each behavior of the window has. XAML switches a behavior on with
/// <c>Behavior.Enabled="True"</c>, so the behavior only says what happens when the value changes.
/// </summary>
internal static class AttachedEnabled
{
    /// <param name="owner">The behavior that owns the property.</param>
    /// <param name="onChanged">Gets the element and the new value. It adds or removes the handlers of the behavior.</param>
    public static DependencyProperty Register(Type owner, Action<DependencyObject, bool> onChanged) =>
        DependencyProperty.RegisterAttached(
            "Enabled",
            typeof(bool),
            owner,
            new PropertyMetadata(false, (element, e) => onChanged(element, e.NewValue is true))
        );
}
