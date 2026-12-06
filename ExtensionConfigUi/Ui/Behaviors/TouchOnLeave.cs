using System.Windows;
using ExtensionConfigUi.ViewModels.Fields;

namespace ExtensionConfigUi.Ui.Behaviors;

/// <summary>
/// Tells a field that the user left it. The field then shows its error. The attached property goes on the frame of a field, and
/// "left" means that the keyboard focus is no longer inside the frame, so moving from the hours to the minutes of a time does not count.
/// </summary>
internal static class TouchOnLeave
{
    public static readonly DependencyProperty EnabledProperty = AttachedEnabled.Register(
        typeof(TouchOnLeave),
        OnEnabledChanged
    );

    public static bool GetEnabled(DependencyObject element) => (bool)element.GetValue(EnabledProperty);

    public static void SetEnabled(DependencyObject element, bool value) => element.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject element, bool enabled)
    {
        if (element is not UIElement frame)
        {
            return;
        }

        frame.IsKeyboardFocusWithinChanged -= OnFocusChanged;
        if (enabled)
        {
            frame.IsKeyboardFocusWithinChanged += OnFocusChanged;
        }
    }

    private static void OnFocusChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is false && sender is FrameworkElement { DataContext: FieldViewModel field })
        {
            field.Touch();
        }
    }
}
